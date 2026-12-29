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

            var result = await db.MovieLoactions
 .Where(L => L.LocationId == id)
 .Select(L => new MovieDto
 {
     Id = L.Movie.MovieId,
     Name = L.Movie.MovieName,
     Language = L.Movie.Language,
     Poster = L.Movie.MoviePoster
 })
 .ToListAsync();                    // fetches only 4 columns
            return result;
        }

        public async Task<List<ShowsDto>> GetAllShows(int MovieId)
        {

            return await db.Shows.Where(M => M.MovieId == MovieId).Select(S=>new ShowsDto
            {
                ShowId = S.ShowId,
                ShowTime = S.ShowDate,
                ScreenId = S.ScreenId,
                ScreenName = S.Screen.ScreenName,
                TheaterId = S.Screen.Theater.TheaterId,
                TheaterName = S.Screen.Theater.TheaterName
               
            }).ToListAsync();


        }
    }
}
