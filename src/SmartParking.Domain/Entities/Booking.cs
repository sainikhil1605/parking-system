using SmartParking.Domain.Enums;

namespace SmartParking.Domain.Entities;

public class Booking
{
    public int BookingId { get; set; }
    public int UserId { get; set; }
    public int SlotId { get; set; }
    public int TimeSlotId { get; set; }
    public DateOnly BookingDate { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.PendingPayment;
    public decimal TotalAmount { get; set; }
    public string ReferenceCode { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CancelledAt { get; set; }

    public User? User { get; set; }
    public ParkingSlot? Slot { get; set; }
    public TimeSlot? TimeSlot { get; set; }
    public Payment? Payment { get; set; }
    public EntryExitLog? EntryExitLog { get; set; }
}
