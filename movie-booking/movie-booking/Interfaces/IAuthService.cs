using movie_booking.DTOs;

namespace movie_booking.Services.Interfaces
{
    public interface IAuthService
    {
        Task<(bool Success, string? Error, AuthResponseDto? User)> Register(RegisterDto dto);
        Task<AuthResponseDto?> Login(LoginDto dto);
    }
}
