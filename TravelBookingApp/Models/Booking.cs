using System.ComponentModel.DataAnnotations;

namespace TravelBookingApp.Models;

public enum BookingStatus { Pending, Confirmed, Cancelled }

public class Booking
{
    public int Id { get; set; }
    public DateTime BookedAt { get; set; } = DateTime.UtcNow;
    [Required(ErrorMessage = "Number of people is required")]
    [Range(1, 20, ErrorMessage = "Number of people must be between 1 and 20")]
    public int NumberOfPeople { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.Pending;
    [Required(ErrorMessage = "Phone number is required")]
    [Phone(ErrorMessage = "Please enter a valid phone number")]
    public string ContactPhone { get; set; } = string.Empty;
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address")]
    public string ContactEmail { get; set; } = string.Empty;
    
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }
    
    public int TripId { get; set; }
    public Trip? Trip { get; set; }
    
    public Payment? Payment { get; set; }

    public decimal TotalPrice => (Trip?.Price ?? 0) * NumberOfPeople;
}