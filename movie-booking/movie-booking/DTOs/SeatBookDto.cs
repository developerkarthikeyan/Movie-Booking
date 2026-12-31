using System.ComponentModel.DataAnnotations;

namespace movie_booking.DTOs
{
    public class SeatBookDto
    {
        [Required]
        public int ShowId { get; set; }

        public int UserId { get; set; } = 1;

        [Required, MinLength(1)]
        public List<int> SeatIds { get; set; } = new();
    }
}
