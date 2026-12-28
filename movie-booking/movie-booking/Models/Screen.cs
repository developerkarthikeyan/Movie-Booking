using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace movie_booking.Models
{
    public class Screen
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ScreenId { get; set; }
        public string ScreenName { get; set; }
        public int TheaterId { get; set; }
        public Theater Theater { get; set; }

        public ICollection<Seat> Seats { get; set; }

        public ICollection<Shows> Shows { get; set; }
    }
}
