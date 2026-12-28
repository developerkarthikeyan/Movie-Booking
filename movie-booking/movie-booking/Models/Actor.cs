using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace movie_booking.Models
{
    public class Actor
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ActorId { get; set; }
        [DataType(DataType.Text),Required]
        public string ActorName { get; set; }
        [DataType(DataType.Text), Required]

        public string ActorImage { get; set; }
        [Required]
        [Range(1, 100, ErrorMessage = "Age must be between 1 and 100.")]

        public int actorAge { get; set; }
    }
}
