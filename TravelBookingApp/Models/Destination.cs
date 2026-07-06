namespace TravelBookingApp.Models;

public enum ClimateType { Tropical, Mediterranean, Continental, Oceanic, Desert, Monsoon, Alpine, Polar }

public class Destination
{
    public int Id { get; set; }
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ImageUrl { get; set; } = string.Empty;
    public ClimateType Climate { get; set; } = ClimateType.Continental;
    public string BestTimeToVisit { get; set; } = string.Empty;
    public string Currency {  get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public bool IsFeatured { get; set; } 
    
    public ICollection<TripDestination> TripDestinations { get; set; } = new List<TripDestination>();
    public ICollection<Hotel> Hotels { get; set; } = new List<Hotel>();
}