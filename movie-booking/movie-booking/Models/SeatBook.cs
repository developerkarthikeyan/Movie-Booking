using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace movie_booking.Models
{
    [Index(nameof(ShowId), nameof(SeatId), IsUnique = true)]
    public class SeatBook
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
      public  int SeatBookId { get; set; }
        public  int ShowId { get; set; }
        public Shows Show { get; set; }
        public Boolean IsBooked { get; set; }
        public int SeatId { get; set; }

        public Seat Seat { get; set; }

    }
}
