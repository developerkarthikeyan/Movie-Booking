using movie_booking.DTOs;

namespace movie_booking.Services.Interfaces
{
    public interface IuserService
    {
        Task<List<UserTicketDto>> GetUserTickets(int userId);
        Task<UserTicketDto?> GetBookingById(int bookingId);
    }
}
