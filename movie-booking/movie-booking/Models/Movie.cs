using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace movie_booking.Models
{
    public class Movie
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MovieId { get; set; }
        [DataType(DataType.Text)]
        public string MovieName { get; set; }
        [DataType(DataType.Text)]

        public string genre { get; set; }
        [DataType(DataType.Text)]

        public string MoviePoster { get; set; }
        [DataType(DataType.Text)]

        public string length { get; set; }
        [DataType(DataType.Text)]

        public string Language { get; set; }

    }
}
