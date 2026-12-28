using Microsoft.AspNetCore.Mvc;
using movie_booking.Services.Interfaces;

namespace movie_booking.Controllers
{
    [Route("api/movies")]
    [ApiController]
    public class MovieController : ControllerBase
    {
        private readonly IMovieInterface service;

        public MovieController(IMovieInterface service)
        {
            this.service = service;
        }

        [HttpGet("location/{id}")]
        public async Task<IActionResult> GetByLocation(int id)
        {
            return Ok(await service.GetallMovies(id));
        }
    }
}
