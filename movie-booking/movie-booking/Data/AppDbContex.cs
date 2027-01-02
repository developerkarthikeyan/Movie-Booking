using Microsoft.EntityFrameworkCore;
using movie_booking.Models;

namespace movie_booking.Data
{
    public class AppDbContex:DbContext
    {
        public AppDbContex(DbContextOptions<AppDbContex> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Avoids two cascade paths from Screen to UserSeatBooks
            modelBuilder.Entity<movie_booking.Models.UserSeatBook>()
                .HasOne(u => u.Seat)
                .WithMany()
                .HasForeignKey(u => u.SeatId)
    .OnDelete(DeleteBehavior.NoAction);


            modelBuilder.Entity<SeatBook>()
        .HasOne(x => x.Seat)
        .WithMany()
        .HasForeignKey(x => x.SeatId)
        .OnDelete(DeleteBehavior.NoAction);


            modelBuilder.Entity<ShowSeatPrice>()
              .HasOne(s => s.Seat)
              .WithMany()
              .HasForeignKey(s => s.SeatId)
              .OnDelete(DeleteBehavior.NoAction);
        }

    
        public  DbSet<movie_booking.Models.User> Users { get; set; }
        public  DbSet<movie_booking.Models.Shows> Shows { get; set; }
        public  DbSet<movie_booking.Models.Seat> Seats { get; set; }
        public  DbSet<movie_booking.Models.SeatBook> SeatBooks { get; set; }
        public  DbSet<movie_booking.Models.BookingDetails> BookingDetails { get; set; }
        public  DbSet<movie_booking.Models.UserSeatBook> UserSeatBooks { get; set; }
        public      DbSet<movie_booking.Models.Movie> Movies { get; set; }
      public  DbSet<movie_booking.Models.Theater> Theatres { get; set; }
        public      DbSet<movie_booking.Models.Screen> Screens { get; set; }
        public      DbSet<movie_booking.Models.MovieActors> MovieActors { get; set; }    
        public      DbSet<movie_booking.Models.Actor> Actors { get; set; }
        public DbSet<movie_booking.Models.Locations> Locations { get; set; }
        public DbSet<movie_booking.Models.MovieLoactions> MovieLoactions { get; set; }

        public DbSet<movie_booking.Models.ShowSeatPrice> ShowSeatPrices { get; set; }
    }
}
