using SmartParking.Domain.Enums;

namespace SmartParking.Domain.Entities;

public class Payment
{
    public int PaymentId { get; set; }
    public int BookingId { get; set; }
    public decimal Amount { get; set; }
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;
    public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
    public string? TransactionReference { get; set; }
    public string Provider { get; set; } = "Manual";
    public string Currency { get; set; } = "USD";

    public Booking? Booking { get; set; }
}
