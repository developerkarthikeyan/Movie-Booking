using Microsoft.EntityFrameworkCore;
using movie_booking.Data;
using movie_booking.DTOs;
using movie_booking.Models;
using movie_booking.Services.Interfaces;

public class SeatBookService : ISeatBookService
{
    private readonly AppDbContex db;

    public SeatBookService(AppDbContex db)
    {
        this.db = db;
    }

    public async Task<BookingResponseDto?> BookSeats(SeatBookDto dto)
    {
        var ids = dto.SeatIds.Distinct().ToList();
        if (ids.Count == 0) return null;

        // Disposing without commit rolls back automatically, including on exceptions
        await using var transaction = await db.Database.BeginTransactionAsync();

        // Checks availability and books in one atomic statement
        var rows = await db.SeatBooks
            .Where(s => s.ShowId == dto.ShowId
                     && ids.Contains(s.SeatId)
                     && !s.IsBooked)
            .ExecuteUpdateAsync(set => set.SetProperty(s => s.IsBooked, true));

        if (rows != ids.Count) return null;
        int totalAmount = await db.ShowSeatPrices.Where(s => s.ShowId == dto.ShowId && ids.Contains(s.SeatId))
            .SumAsync(s => s.SeatPrice);
        var booking = new BookingDetails
        {
            ShowId = dto.ShowId,
            UserId = dto.UserId > 0 ? dto.UserId : 1,
            BookingDate = DateTime.UtcNow,
            TotalAmount = totalAmount
        };
        db.BookingDetails.Add(booking);
        await db.SaveChangesAsync();

        db.UserSeatBooks.AddRange(ids.Select(seatId => new UserSeatBook
        {
            BookingDetailsId = booking.BookingDetailsId,
            SeatId = seatId
        }));
        await db.SaveChangesAsync();

        await transaction.CommitAsync();

        return new BookingResponseDto
        {
            BookingDetailsId = booking.BookingDetailsId,
            ShowId = booking.ShowId,
            UserId = booking.UserId,
            BookingDate = booking.BookingDate,
            SeatIds = ids,
            Message = "Seats booked successfully."
        };
    }

    public async Task<bool> CancelBooking(int bookingId)
    {
        await using var transaction = await db.Database.BeginTransactionAsync();

        var booking = await db.BookingDetails
            .Include(b => b.UserSeatBookings)
            .FirstOrDefaultAsync(b => b.BookingDetailsId == bookingId);

        if (booking == null)
        {
            return false;
        }

        var seatIds = booking.UserSeatBookings.Select(u => u.SeatId).ToList();
        if (seatIds.Count > 0)
        {
            await db.SeatBooks
                .Where(s => s.ShowId == booking.ShowId && seatIds.Contains(s.SeatId))
                .ExecuteUpdateAsync(set => set.SetProperty(s => s.IsBooked, false));

            db.UserSeatBooks.RemoveRange(booking.UserSeatBookings);
        }

        db.BookingDetails.Remove(booking);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();

        return true;
    }
}
