namespace movie_booking.DTOs
{
    public class ShowsDto
    {
        public int ShowId { get; set; }
        public int ScreenId { get; set; }
        public DateTime ShowTime { get; set; }
        public string   TheaterName { get; set; }
        public int TheaterId { get; set; }
        public string ScreenName { get; set; }
    }
}
