using movie_booking.DTOs;

namespace movie_booking.Services.Interfaces
{
    public interface ISeatService
    {

        public Task<List<SeatShowDto>> GetSeatDetails(int ShowId);


    }
}
