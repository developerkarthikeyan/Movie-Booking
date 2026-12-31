using Microsoft.AspNetCore.Mvc;
using movie_booking.Services.Interfaces;

namespace movie_booking.Controllers
{
    [Route("api/shows")]
    [ApiController]
    public class ShowsController : ControllerBase
    {
        private readonly IMovieInterface movieService;
        private readonly ISeatService seatService;

        public ShowsController(IMovieInterface movieService, ISeatService seatService)
        {
            this.movieService = movieService;
            this.seatService = seatService;
        }

        [HttpGet]
        public async Task<IActionResult> GetShows(
            [FromQuery] int movieId,
            [FromQuery] int? locationId = null,
            [FromQuery] DateTime? date = null)
        {
            if (movieId <= 0)
            {
                return BadRequest("A valid movieId query parameter is required.");
            }

            return Ok(await movieService.GetAllShows(movieId, locationId, date));
        }

        [HttpGet("{showId:int}/seats")]
        public async Task<IActionResult> GetSeats([FromRoute] int showId)
        {
            return Ok(await seatService.GetSeatDetails(showId));
        }
    }
}
