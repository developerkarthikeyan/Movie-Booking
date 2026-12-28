using Microsoft.EntityFrameworkCore;
using movie_booking.Data;
using movie_booking.DTOs;
using movie_booking.Models;
using movie_booking.Services.Interfaces;

namespace movie_booking.Services
{
    public class MovieServce : IMovieInterface
    {
        private readonly AppDbContex db;

        public MovieServce(AppDbContex db)
        {
            this.db = db;
        }

        public async Task<List<MovieDto>> GetallMovies(int id)
        {
            return await db.MovieLoactions
                           .Where(L => L.LocationId == id)
                           .Select(L => new MovieDto
                           {
                               Id = L.Movie.MovieId,
                               Name = L.Movie.MovieName,
                               Language = L.Movie.Language,
                               Poster = L.Movie.MoviePoster
                           })
                           .ToListAsync();
        }

        public async Task<List<Shows>> GetAllShows(int MovieId)
        {
            return await db.Shows.Where(x => x.MovieId == MovieId).ToListAsync();
        }
    }
}
