using Microsoft.EntityFrameworkCore;
using MCTicket.Models;

namespace MCTicket.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Trip> Trips { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            modelBuilder.Entity<Reservation>()
                .HasOne(r => r.SavedTrip)
                .WithMany()
                .HasForeignKey(r => r.TripId);

            
            modelBuilder.Entity<Reservation>()
                .HasMany(r => r.Passengers)
                .WithOne()
                .OnDelete(DeleteBehavior.Cascade);

           
            modelBuilder.Entity<PassengerInfo>()
                .OwnsOne(p => p.SelectedSeat, seat =>
                {
                    seat.Property(s => s.SeatNumber).HasColumnName("SeatNumber");
                    seat.Property(s => s.Gender).HasColumnName("SeatGender");
                    seat.Property(s => s.Status).HasColumnName("SeatStatus");
                    
                });
        }
    }
}