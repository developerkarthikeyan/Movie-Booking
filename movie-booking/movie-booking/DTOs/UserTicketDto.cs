namespace movie_booking.DTOs
{
    public class UserTicketDto
    {
        public int BookingDetailsId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string TheaterName { get; set; } = string.Empty;
        public string ScreenName { get; set; } = string.Empty;
        public string MovieName { get; set; } = string.Empty;
        public DateTime ShowTime { get; set; }
        public DateTime BookingDate { get; set; }
        public int TotalAmount { get; set; }
        public List<string> SeatNumbers { get; set; } = new();
    }
}