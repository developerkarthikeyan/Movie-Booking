using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using movie_booking.Data;
using movie_booking.DTOs;
using movie_booking.Models;
using movie_booking.Services.Interfaces;

namespace movie_booking.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContex db;
        private readonly PasswordHasher<User> passwordHasher = new();

        public AuthService(AppDbContex db)
        {
            this.db = db;
        }

        public async Task<(bool Success, string? Error, AuthResponseDto? User)> Register(RegisterDto dto)
        {
            var normalizedEmail = dto.Email.Trim().ToLowerInvariant();
            var exists = await db.Users.AnyAsync(u => u.Email.ToLower() == normalizedEmail);
            if (exists)
            {
                return (false, "An account with this email already exists.", null);
            }

            var user = new User
            {
                UserName = dto.UserName.Trim(),
                Email = normalizedEmail
            };
            user.Password = passwordHasher.HashPassword(user, dto.Password);

            db.Users.Add(user);
            await db.SaveChangesAsync();

            return (true, null, new AuthResponseDto
            {
                UserId = user.UserId,
                UserName = user.UserName,
                Email = user.Email
            });
        }

        public async Task<AuthResponseDto?> Login(LoginDto dto)
        {
            var normalizedEmail = dto.Email.Trim().ToLowerInvariant();
            var user = await db.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail);
            if (user == null)
            {
                return null;
            }

            var verified = false;
            try
            {
                var result = passwordHasher.VerifyHashedPassword(user, user.Password, dto.Password);
                verified = result == PasswordVerificationResult.Success
                    || result == PasswordVerificationResult.SuccessRehashNeeded;
            }
            catch (FormatException)
            {
                // Fallback for legacy seeded plaintext passwords; upgrade to hash on login
                if (user.Password == dto.Password)
                {
                    verified = true;
                    user.Password = passwordHasher.HashPassword(user, dto.Password);
                    await db.SaveChangesAsync();
                }
            }

            if (!verified)
            {
                return null;
            }

            return new AuthResponseDto
            {
                UserId = user.UserId,
                UserName = user.UserName,
                Email = user.Email
            };
        }
    }
}
