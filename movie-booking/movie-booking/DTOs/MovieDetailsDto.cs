namespace movie_booking.DTOs
{
    public class ActorDto
    {
        public int ActorId { get; set; }
        public string ActorName { get; set; } = string.Empty;
        public string ActorImage { get; set; } = string.Empty;
        public int ActorAge { get; set; }
    }

    public class MovieDetailsDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public string Poster { get; set; } = string.Empty;
        public string Length { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;
        public List<ActorDto> Actors { get; set; } = new();
    }
}
