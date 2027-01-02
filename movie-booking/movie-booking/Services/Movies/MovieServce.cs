using Microsoft.EntityFrameworkCore;
using movie_booking.Data;
using movie_booking.DTOs;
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

        public async Task<List<MovieDto>> GetallMovies(int locationId)
        {
            return await db.MovieLoactions
                .Where(l => l.LocationId == locationId)
                .Select(l => new MovieDto
                {
                    Id = l.Movie.MovieId,
                    Name = l.Movie.MovieName,
                    Language = l.Movie.Language,
                    Poster = l.Movie.MoviePoster
                })
                .ToListAsync();
        }

        public async Task<MovieDetailsDto?> GetMovieById(int movieId)
        {
            var movie = await db.Movies
                .Where(m => m.MovieId == movieId)
                .Select(m => new MovieDetailsDto
                {
                    Id = m.MovieId,
                    Name = m.MovieName,
                    Genre = m.genre,
                    Poster = m.MoviePoster,
                    Length = m.length,
                    Language = m.Language
                })
                .FirstOrDefaultAsync();

            if (movie == null)
            {
                return null;
            }

            movie.Actors = await db.MovieActors
                .Where(ma => ma.MovieId == movieId)
                .Select(ma => new ActorDto
                {
                    ActorId = ma.Actor.ActorId,
                    ActorName = ma.Actor.ActorName,
                    ActorImage = ma.Actor.ActorImage,
                    ActorAge = ma.Actor.actorAge
                })
                .ToListAsync();

            return movie;
        }

        public async Task<List<ShowsDto>> GetAllShows(int movieId, int theaterId, DateTime Date)
        {

           return
                    await db.Shows.Where(s => s.MovieId == movieId && s.Screen.Theater.TheaterId == theaterId && s.ShowDate.Date == Date.Date)
            .Select(s => new ShowsDto
            {
                ShowId = s.ShowId,
                ShowTime = s.ShowDate,
                ScreenId = s.ScreenId,
                ScreenName = s.Screen.ScreenName,
                TheaterId = s.Screen.Theater.TheaterId,
                TheaterName = s.Screen.Theater.TheaterName
            }).ToListAsync();
            //var query = db.Shows.Where(s => s.MovieId == movieId);

            //if (locationId.HasValue)
            //{
            //    query = query.Where(s => s.Screen.Theater.LocationId == locationId.Value);
            //}

            //if (date.HasValue)
            //{
            //    var start = date.Value.Date;
            //    var end = start.AddDays(1);
            //    query = query.Where(s => s.ShowDate >= start && s.ShowDate < end);
            //}

            //return await query
            //    .OrderBy(s => s.ShowDate)
            //    .Select(s => new ShowsDto
            //    {
            //        ShowId = s.ShowId,
            //        ShowTime = s.ShowDate,
            //        ScreenId = s.ScreenId,
            //        ScreenName = s.Screen.ScreenName,
            //        TheaterId = s.Screen.Theater.TheaterId,
            //        TheaterName = s.Screen.Theater.TheaterName
            //    })
            //    .ToListAsync();
        }
    }
}
