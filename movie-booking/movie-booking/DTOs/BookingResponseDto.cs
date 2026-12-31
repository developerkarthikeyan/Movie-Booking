namespace movie_booking.DTOs
{
    public class BookingResponseDto
    {
        public int BookingDetailsId { get; set; }
        public int ShowId { get; set; }
        public int UserId { get; set; }
        public DateTime BookingDate { get; set; }
        public List<int> SeatIds { get; set; } = new();
        public string Message { get; set; } = string.Empty;
    }
}
