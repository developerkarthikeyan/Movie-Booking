using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace movie_booking.Models
{
    public class Shows
    {
        
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ShowId { get; set; }

        public int MovieId { get; set; }
        public Movie Movie { get; set; }
        public int ScreenId { get; set; }
        public Screen Screen { get; set; }
        public DateTime ShowDate { get; set; }
        public ICollection<ShowSeatPrice> ShowSeatPrices { get; set; }
    }
}
