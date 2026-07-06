namespace TravelBookingApp.Models;

public class TripCategory
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string IconClass { get; set; } = string.Empty;
    public string ColorClass { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    
    public ICollection<Trip> Trips { get; set; } = new List<Trip>();
}