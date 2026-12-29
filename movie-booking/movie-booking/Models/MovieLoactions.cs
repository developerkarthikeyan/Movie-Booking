using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace movie_booking.Models
{
    public class MovieLoactions
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MovieLoactionId { get; set; }
        public int MovieId { get; set; }
        public int LocationId { get; set; }
        public Movie Movie { get; set; }
        [ForeignKey(nameof(LocationId))]
        public Locations Locations { get; set; }
    }
}
