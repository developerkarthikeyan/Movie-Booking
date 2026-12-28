namespace movie_booking.Models
{
    public class MovieActors
    {
        public int MovieActorsId { get; set; }
        public int MovieId { get; set; }
        public int ActorId { get; set; }
        public Movie Movie { get; set; }
        public Actor Actor { get; set; }
    }
}
