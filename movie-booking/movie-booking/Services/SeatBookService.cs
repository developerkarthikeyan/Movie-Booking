using movie_booking.Data;
using movie_booking.DTOs;
using movie_booking.Models;
using movie_booking.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
public class SeatBookService : ISeatBookService
{
    private readonly AppDbContex db;

    public SeatBookService(AppDbContex db)
    {
        this.db = db;
    }

    public async Task<bool> BookSeats(SeatBookDto dto)
    {
        var ids = dto.SeatIds.Distinct().ToList();
        if (ids.Count == 0) return false;

        // Disposing without commit rolls back automatically, including on exceptions
        await using var transaction = await db.Database.BeginTransactionAsync();

        // Checks availability and books in one atomic statement
        var rows = await db.SeatBooks
            .Where(s => s.ShowId == dto.ShowId
                     && ids.Contains(s.SeatId)
                     && !s.IsBooked)
            .ExecuteUpdateAsync(set => set.SetProperty(s => s.IsBooked, true));

        if (rows != ids.Count) return false;

        var booking = new BookingDetails { ShowId = dto.ShowId, UserId = 1 };
        db.BookingDetails.Add(booking);
        await db.SaveChangesAsync();   // EF fills booking.BookingDetailsId here

        db.UserSeatBooks.AddRange(ids.Select(seatId => new UserSeatBook
        {
            BookingDetailsId = booking.BookingDetailsId,
            SeatId = seatId
        }));
        await db.SaveChangesAsync();

        await transaction.CommitAsync();
        return true;
    }
}