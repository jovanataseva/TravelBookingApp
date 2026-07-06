using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TravelBookingApp.Models;

namespace TravelBookingApp.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<ApplicationUser> ApplicationUsers { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<DailyPlan> DailyPlans { get; set; }
    public DbSet<Destination> Destinations { get; set; }
    public DbSet<Hotel> Hotels { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<Review> Reviews { get; set; }
    public DbSet<Trip> Trips { get; set; }
    public DbSet<TripCategory> TripCategories { get; set; }
    public DbSet<TripDestination> TripDestinations { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        
        builder.Entity<Booking>()
            .HasOne(b => b.Trip)
            .WithMany(t => t.Bookings)
            .HasForeignKey(b => b.TripId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.Entity<Booking>()
            .HasOne(b => b.User)
            .WithMany(u => u.Bookings)
            .HasForeignKey(b => b.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.Entity<Payment>()
            .HasOne(p => p.Booking)
            .WithOne(b => b.Payment)
            .HasForeignKey<Payment>(p => p.BookingId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.Entity<Review>()
            .HasOne(r => r.Trip)
            .WithMany(t => t.Reviews)
            .HasForeignKey(r => r.TripId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.Entity<TripDestination>()
            .HasOne(td => td.Trip)
            .WithMany(t => t.TripDestinations)
            .HasForeignKey(td => td.TripId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.Entity<TripDestination>()
            .HasOne(td => td.Destination)
            .WithMany(d => d.TripDestinations)
            .HasForeignKey(td => td.DestinationId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.Entity<Hotel>()
            .HasOne(h => h.Destination)
            .WithMany(d => d.Hotels)
            .HasForeignKey(h => h.DestinationId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.Entity<Trip>()
            .HasOne(t => t.Hotel)
            .WithMany(h => h.Trips)
            .HasForeignKey(t => t.HotelId)
            .OnDelete(DeleteBehavior.SetNull);
            
        builder.Entity<Trip>()
            .Property(t => t.Price)
            .HasColumnType("decimal(18,2)");
        
        builder.Entity<Payment>()
            .Property(p => p.Amount)
            .HasColumnType("decimal(18,2)");

        builder.Entity<TripCategory>().HasData(
            new TripCategory { Id = 1, Name = "Adventure", IconClass = "fa-mountain", ColorClass = "text-success", Description = "Adveture trips" },
            new TripCategory { Id = 2, Name = "Beach", IconClass = "fa-umbrella-beach", ColorClass = "text-warning", Description = "Beach trips" },
            new TripCategory { Id = 3, Name = "Cultural", IconClass = "fa-landmark", ColorClass = "text-primary", Description = "Cultural and historical trips" },
            new TripCategory { Id = 4, Name = "Luxury", IconClass = "fa-crown", ColorClass = "text-danger", Description = "Luxury trips" }
        );
    }
}