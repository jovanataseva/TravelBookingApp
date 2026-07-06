using System.ComponentModel.DataAnnotations;

namespace TravelBookingApp.Models;

public enum TripFeatures { AllMeals, AirportTransfer, GuidedTours, TravelInsurance, Flights, Excursions }

public class Trip
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Title is required")]
    [StringLength(200,  ErrorMessage = "Title cannot be longer than 200 characters")]
    public string Title { get; set; } = string.Empty;
    [Required(ErrorMessage = "Description is required")]
    public string Description { get; set; } = string.Empty;
    public string? ImageUrl { get; set; } = string.Empty;
    [Required(ErrorMessage = "Departure date is required")]
    public DateTime DepartureDate { get; set; }
    [Required(ErrorMessage = "Return date is required")]
    public DateTime ReturnDate { get; set; }
    [Required(ErrorMessage = "Price is required")]
    [Range(0.01, 100000, ErrorMessage = "Price must be greater than 0")]
    public decimal Price { get; set; }
    [Required(ErrorMessage = "Capacity is required")]
    [Range(1, 1000, ErrorMessage = "Capacity must be between 1 and 1000")]
    public int Capacity { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsFeatured { get; set; }
    public string Includes { get; set; } = string.Empty;
    
    public int TripCategoryId { get; set; }
    public TripCategory? TripCategory { get; set; }
    
    public int? HotelId { get; set; }
    public Hotel? Hotel { get; set; }
    
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    public ICollection<TripDestination> TripDestinations { get; set; } = new List<TripDestination>();
    public ICollection<DailyPlan> DailyPlans { get; set; } = new List<DailyPlan>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();

    public int DurationDays => (ReturnDate - DepartureDate).Days + 1;
    public int AvailableSeats => Capacity - Bookings.Where(b => b.Status != BookingStatus.Cancelled).Sum(b => b.NumberOfPeople);
    public bool IsSoldOut => AvailableSeats <= 0;
    public double AverageRating => Reviews.Any() ? Reviews.Average(r => r.Rating) : 0;

    public List<TripFeatures> IncludesList => string.IsNullOrEmpty(Includes)
        ? new List<TripFeatures>()
        : Includes.Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(a => Enum.TryParse<TripFeatures>(a.Trim(), out var result) ? result : (TripFeatures?)null)
            .Where(a => a.HasValue)
            .Select(a => a!.Value)
            .ToList();

    public List<TripFeatures> ExcludesList => Enum.GetValues(typeof(TripFeatures))
        .Cast<TripFeatures>()
        .Where(a => !IncludesList.Contains(a))
        .ToList();
}