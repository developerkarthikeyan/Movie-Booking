using Microsoft.EntityFrameworkCore;
using movie_booking.Data;
using movie_booking.DTOs;
using movie_booking.Services.Interfaces;
namespace movie_booking.Services
{
    public class SeatServeService : ISeatService
    {
        private readonly AppDbContex db;

        public SeatServeService(AppDbContex db)
        {
            this.db = db;
        }

        public async Task<List<SeatShowDto>> GetSeatDetails(int showId)
        {
            return await db.SeatBooks
                .Where(s => s.ShowId == showId)
                .OrderBy(s => s.Seat.SeatNumber)
                .Select(d => new SeatShowDto
                {
                    SeatBookId = d.SeatBookId,
                    ShowId = d.ShowId,
                    IsBooked = d.IsBooked,
                    SeatId = d.SeatId,
                    SeatNumber = d.Seat.SeatNumber,
                    SeatPrice = d.Show.ShowSeatPrices.Where(p => p.SeatId == d.SeatId)
            .Select(p => p.SeatPrice)
            .FirstOrDefault()

                })
                .ToListAsync();
        }
    }
}
