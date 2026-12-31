using movie_booking.DTOs;

namespace movie_booking.Services.Interfaces
{
    public interface IMovieInterface
    {
        Task<List<MovieDto>> GetallMovies(int locationId);
        Task<MovieDetailsDto?> GetMovieById(int movieId);
        Task<List<ShowsDto>> GetAllShows(int movieId, int? locationId = null, DateTime? date = null);
    }
}
