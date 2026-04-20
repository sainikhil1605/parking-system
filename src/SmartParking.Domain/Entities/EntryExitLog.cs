namespace SmartParking.Domain.Entities;

public class EntryExitLog
{
    public int LogId { get; set; }
    public int BookingId { get; set; }
    public DateTime? EntryTime { get; set; }
    public DateTime? ExitTime { get; set; }
    public decimal DurationHours { get; set; }
    public decimal ExtraCharges { get; set; }
    public int? CheckedInByUserId { get; set; }
    public int? CheckedOutByUserId { get; set; }

    public Booking? Booking { get; set; }
}
