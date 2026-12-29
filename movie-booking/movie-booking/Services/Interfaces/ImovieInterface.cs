using movie_booking.DTOs;
using movie_booking.Models;

namespace movie_booking.Services.Interfaces
{
    public interface IMovieInterface
    {
        Task<List<ShowsDto>> GetAllShows(int MovieId);
        Task<List<MovieDto>> GetallMovies(int id);
    }
}
