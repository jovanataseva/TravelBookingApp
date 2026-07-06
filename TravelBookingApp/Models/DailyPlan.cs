namespace TravelBookingApp.Models;

public enum MealPlanType { NoMeals, BreakfastOnly, HalfBoard, FullBoard, AllInclusive }

public enum AccommodationType { InTransit, Hotel }

public class DailyPlan
{
    public int Id { get; set; }
    public int DayNumber { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public MealPlanType MealPlan { get; set; } = MealPlanType.NoMeals;
    public AccommodationType Accommodation { get; set; } = AccommodationType.Hotel;
    
    public int TripId { get; set; }
    public Trip? Trip { get; set; }
}