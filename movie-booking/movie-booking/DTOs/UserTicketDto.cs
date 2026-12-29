namespace movie_booking.DTOs
{
    public class UserTicketDto
    {
        public string UserName { get; set; }
        public string TheaterName { get; set; }
        public string MovieName { get; set; }
        public DateTime ShowTime { get; set; }
        public List<int> SeatNumber { get; set; }
    }
}