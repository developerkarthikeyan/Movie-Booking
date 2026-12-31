using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace movie_booking.Models
{
    public class ShowSeatPrice
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ShowSeatPriceId { get; set; }
        public int ShowId { get; set; }
        public int SeatPrice { get; set; }
        public Seat Seat { get; set; }
        public int SeatId { get; set; }
        public Shows Show { get; set; }



    }
}
