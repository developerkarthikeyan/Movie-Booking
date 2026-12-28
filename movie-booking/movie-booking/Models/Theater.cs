using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace movie_booking.Models
{
    public class Theater
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
      public int TheaterId { get; set; }

        public string TheaterName { get; set; }
public int LocationId { get; set; }
        public Locations Locations { get; set; }

        public ICollection<Screen> Screens { get; set; }


    }
}
