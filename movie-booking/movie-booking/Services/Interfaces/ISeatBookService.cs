using movie_booking.DTOs;

namespace movie_booking.Services.Interfaces
{
    public interface ISeatBookService
    {
        public Task<bool> BookSeats(SeatBookDto seatBookDto);
    }
}
