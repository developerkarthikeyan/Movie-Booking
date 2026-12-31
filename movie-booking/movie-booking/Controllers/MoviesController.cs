using Microsoft.AspNetCore.Mvc;
using movie_booking.Services.Interfaces;

namespace movie_booking.Controllers
{
    [Route("api/movies")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private readonly IMovieInterface movieService;

        public MoviesController(IMovieInterface movieService)
        {
            this.movieService = movieService;
        }

        [HttpGet]
        public async Task<IActionResult> GetByLocation([FromQuery] int locationId)
        {
            if (locationId <= 0)
            {
                return BadRequest("A valid locationId query parameter is required.");
            }

            return Ok(await movieService.GetallMovies(locationId));
        }

        [HttpGet("{movieId:int}")]
        public async Task<IActionResult> GetById([FromRoute] int movieId)
        { 
            var movie = await movieService.GetMovieById(movieId);
            if (movie == null)
            {
                return NotFound("Movie not found.");
            }

            return Ok(movie);
        }
    }
}
