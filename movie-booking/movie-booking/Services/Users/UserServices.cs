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

        public async Task<List<UserTicketDto>> GetUserTickets(int userId)
        {
            return await db.BookingDetails
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.BookingDate)
                .Select(d => new UserTicketDto
                {
                    BookingDetailsId = d.BookingDetailsId,
                    UserName = d.User.UserName,
                    TheaterName = d.Show.Screen.Theater.TheaterName,
                    ScreenName = d.Show.Screen.ScreenName,
                    MovieName = d.Show.Movie.MovieName,
                    ShowTime = d.Show.ShowDate,
                    BookingDate = d.BookingDate,
                    TotalAmount = d.TotalAmount,
                    SeatNumbers = d.UserSeatBookings
                        .Select(s => s.Seat.SeatNumber)
                        .ToList()
                })
                .ToListAsync();
        }

        public async Task<UserTicketDto?> GetBookingById(int bookingId)
        {
            return await db.BookingDetails
                .Where(b => b.BookingDetailsId == bookingId)
                .Select(d => new UserTicketDto
                {
                    BookingDetailsId = d.BookingDetailsId,
                    UserName = d.User.UserName,
                    TheaterName = d.Show.Screen.Theater.TheaterName,
                    ScreenName = d.Show.Screen.ScreenName,
                    MovieName = d.Show.Movie.MovieName,
                    ShowTime = d.Show.ShowDate,
                    BookingDate = d.BookingDate,
                    TotalAmount = d.TotalAmount,
                    SeatNumbers = d.UserSeatBookings
                        .Select(s => s.Seat.SeatNumber)
                        .ToList()
                })
                .FirstOrDefaultAsync();
        }
    }
}
