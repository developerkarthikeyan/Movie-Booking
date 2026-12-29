using Microsoft.AspNetCore.Mvc;
using movie_booking.DTOs;
using movie_booking.Models;
using movie_booking.Services.Interfaces;

namespace movie_booking.Controllers
{
    [Route("api/movies")]
    [ApiController]
    public class MovieController : ControllerBase
    {
        private readonly IMovieInterface service;
        private readonly ISeatBookService seatBookService;
        private readonly ISeatService getseats;
        private readonly IuserService userService;


        public MovieController(IMovieInterface service, ISeatBookService seatBookService, ISeatService getseats,IuserService userService)
        {
            this.service = service;
            this.seatBookService = seatBookService;
            this.getseats = getseats;
            this.userService = userService;

        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByLocation([FromRoute] int id)
        {
            return Ok(await service.GetallMovies(id));
        }

        [HttpGet("shows/{MovieId}")]
        public async Task<IActionResult> GetShows([FromRoute] int MovieId)
        {
            return Ok(await service.GetAllShows(MovieId));
        }

        [HttpGet("seats/{id}")]
        public  async Task<IActionResult> GetSeats(int id)
        {
                       return Ok(await getseats.GetSeatDetails(id));

        }


        [HttpPost("book-seats")]
        public async Task<IActionResult> BookSeats([FromBody] SeatBookDto seatBookDto)
        {
            var result = await seatBookService.BookSeats(seatBookDto);
            if (result)
            {
                return Ok("Seats booked successfully.");
            }
            else
            {
                return BadRequest("Failed to book seats.");
            }
        }
        [HttpGet("user-ticket/{userId}")]

        public async Task<IActionResult> GetUserTicket([FromRoute ]int userId)
        {
            var userTicket = await userService.GetUserTicket(userId);
            if (userTicket != null)
            {
                return Ok(userTicket);
            }
            else
            {
                return NotFound("User ticket not found.");
            }
        }
    }
}
