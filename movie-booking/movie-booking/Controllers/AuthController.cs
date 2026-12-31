using Microsoft.AspNetCore.Mvc;
using movie_booking.DTOs;
using movie_booking.Services.Interfaces;

namespace movie_booking.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService authService;

        public AuthController(IAuthService authService)
        {
            this.authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            var (success, error, user) = await authService.Register(dto);
            if (!success)
            {
                return Conflict(new { message = error });
            }

            return Ok(user);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var user = await authService.Login(dto);
            if (user == null)
            {
                return Unauthorized(new { message = "Invalid email or password." });
            }

            return Ok(user);
        }
    }
}
