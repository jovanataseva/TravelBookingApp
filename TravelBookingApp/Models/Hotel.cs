namespace TravelBookingApp.Models;

public enum HotelStars { One = 1, Two = 2, Three = 3, Four = 4, Five = 5 }

public enum HotelAmenity { FreeWiFi, SwimmingPool, Spa, Gym, Restaurant, Bar, RoomService, FreeParking, AirContitioning, BeachAccess }
public class Hotel
{
    public  int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public HotelStars Stars { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? ImageUrl { get; set; } = string.Empty;
    public string Amenities { get; set; } = string.Empty;
    public decimal PricePerNight { get; set; }
    
    public int DestinationId { get; set; }
    public Destination? Destination { get; set; } 
    
    public ICollection<Trip> Trips { get; set; } = new List<Trip>();
    
    public List<HotelAmenity> AmenitiesList => string.IsNullOrEmpty(Amenities) ?
        new List<HotelAmenity>() :
        Amenities.Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(a => Enum.TryParse<HotelAmenity>(a.Trim(), out var result) ? result : (HotelAmenity?)null)
            .Where(a => a.HasValue)
            .Select(a => a!.Value)
            .ToList();
}