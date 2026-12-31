using movie_booking.DTOs;

namespace movie_booking.Services.Interfaces
{
    public interface ISeatBookService
    {
        Task<BookingResponseDto?> BookSeats(SeatBookDto seatBookDto);
        Task<bool> CancelBooking(int bookingId);
    }
}
