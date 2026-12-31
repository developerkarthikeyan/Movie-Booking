using Microsoft.AspNetCore.Mvc;
using movie_booking.DTOs;
using movie_booking.Services.Interfaces;

namespace movie_booking.Controllers
{
    [Route("api/bookings")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        private readonly ISeatBookService seatBookService;
        private readonly IuserService userService;

        public BookingsController(ISeatBookService seatBookService, IuserService userService)
        {
            this.seatBookService = seatBookService;
            this.userService = userService;
        }

        [HttpPost]
        public async Task<IActionResult> BookSeats([FromBody] SeatBookDto seatBookDto)
        {
            var result = await seatBookService.BookSeats(seatBookDto);
            if (result == null)
            {
                return BadRequest("Failed to book seats. One or more seats are unavailable.");
            }

            return CreatedAtAction(nameof(GetById), new { bookingId = result.BookingDetailsId }, result);
        }

        [HttpGet("{bookingId:int}")]
        public async Task<IActionResult> GetById([FromRoute] int bookingId)
        {
            var ticket = await userService.GetBookingById(bookingId);
            if (ticket == null)
            {
                return NotFound("Booking not found.");
            }

            return Ok(ticket);
        }

        [HttpGet("user/{userId:int}")]
        public async Task<IActionResult> GetUserTickets([FromRoute] int userId)
        {
            var tickets = await userService.GetUserTickets(userId);
            return Ok(tickets);
        }

        [HttpPost("{bookingId:int}/cancel")]
        public async Task<IActionResult> CancelBooking([FromRoute] int bookingId)
        {
            var cancelled = await seatBookService.CancelBooking(bookingId);
            if (!cancelled)
            {
                return NotFound("Booking not found.");
            }

            return Ok(new { message = "Booking cancelled successfully." });
        }
    }
}
