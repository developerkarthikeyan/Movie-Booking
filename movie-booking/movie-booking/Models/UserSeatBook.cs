using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace movie_booking.Models
{
    public class UserSeatBook

    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
       public int UserSeatBookId { get; set; }
        public int BookingDetailsId { get; set; }

        public BookingDetails BookingDetails { get; set; }
        public int SeatId { get; set; }
        public Seat Seat { get; set; }

    }
}
