namespace movie_booking.DTOs
{
    public class SeatShowDto
    {
        public int SeatBookId { get; set; }
        public int ShowId { get; set; }
        public bool IsBooked { get; set; }
        public int SeatId { get; set; }
        public string SeatNumber { get; set; } = string.Empty;
        public int SeatPrice { get; set; }
    }
}
