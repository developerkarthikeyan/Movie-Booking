using movie_booking.DTOs;

namespace movie_booking.Services.Interfaces
{
    public interface IuserService
    {
        public Task<UserTicketDto> GetUserTicket(int userId);
    }
}
