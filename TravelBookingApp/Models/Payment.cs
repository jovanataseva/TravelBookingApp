namespace TravelBookingApp.Models;

public enum PaymentStatus { Pending, Completed, Refunded }
public enum PaymentMethod { CreditCard, DebitCard, PayPal }

public class Payment
{
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaidAt { get; set; } = DateTime.UtcNow;
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public PaymentMethod Method { get; set; }
    public string TransactionId { get; set; } = Guid.NewGuid().ToString();
    public string? Notes { get; set; }
    
    public int BookingId { get; set; }
    public Booking? Booking { get; set; }
}