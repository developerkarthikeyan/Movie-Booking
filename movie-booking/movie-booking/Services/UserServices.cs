using Microsoft.EntityFrameworkCore;
using movie_booking.Data;
using movie_booking.DTOs;
using movie_booking.Services.Interfaces;

namespace movie_booking.Services
{
    public class UserServices : IuserService
    {
        private readonly AppDbContex db;
        public UserServices(AppDbContex db)
        {
            this.db = db;
        }
        public async Task<UserTicketDto> GetUserTicket(int userId)
           
        {
            return await db.BookingDetails
    .Where(B => B.UserId == userId)
    .Select(D => new UserTicketDto
    {
        UserName = D.User.UserName,
        TheaterName = D.Show.Screen.Theater.TheaterName,
        MovieName = D.Show.Movie.MovieName,
        ShowTime = D.Show.ShowDate,
        SeatNumber = D.UserSeatBookings
            .Select(S => S.SeatId)
            .ToList()
    })
    .FirstOrDefaultAsync();
        }
    }
}

