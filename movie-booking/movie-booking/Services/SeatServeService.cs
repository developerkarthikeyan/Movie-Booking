using movie_booking.Data;
using movie_booking.DTOs;
using movie_booking.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace movie_booking.Services
{
    public class SeatServeService : ISeatService
    {
        private readonly AppDbContex db;

    public SeatServeService( AppDbContex db)
    {
        this.db = db;

    }    public async Task<List<SeatShowDto>> GetSeatDetails(int ShowId)
        {
            //throw new NotImplementedException();
            return  await db.SeatBooks.Where(S=>S.ShowId==ShowId).Select(D=>new SeatShowDto
            {
                SeatBookId = D.SeatBookId,
                ShowId = D.ShowId,
                IsBooked = D.IsBooked,
                SeatId = D.SeatId
            }).ToListAsync();
          

        }
    }
}
