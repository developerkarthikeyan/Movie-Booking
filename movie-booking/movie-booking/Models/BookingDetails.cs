using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace movie_booking.Models
{
    public class BookingDetails
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int BookingDetailsId { get; set; }

        public int ShowId { get; set; }
        public Shows Show { get; set; }

       public int UserId { get; set; }
        public User User { get; set; }
        public List<UserSeatBook> UserSeatBookings { get; set; }
        public DateTime BookingDate { get; set; }
        public int TotalAmount { get; set; } = 0;

    }
}
