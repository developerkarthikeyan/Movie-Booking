using movie_booking.Models;

namespace movie_booking.DTOs
{
    public class SeatShowDto
    {
        public int SeatBookId { get; set; }
        public int ShowId { get; set; }
        public Boolean IsBooked { get; set; }
        public int SeatId { get; set; }

    }
}
