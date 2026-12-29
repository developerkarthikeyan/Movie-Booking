using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace movie_booking.Models
{
    public class Locations
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int LocationId { get; set; }

        public string LocationName { get; set; }

       public ICollection<MovieLoactions> MovieLocationId { get; set; }
        public ICollection<Theater> Theaters { get; set; }

    }
}
