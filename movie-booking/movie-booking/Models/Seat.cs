using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace movie_booking.Models
{
    public class Seat
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SeatId { get; set; }
        [Required]
        public string SeatNumber { get; set; }
        [Required]
        public int ScreenId { get; set; }
        public Screen Screen { get; set; }
    }
}
