namespace SmartParking.Domain.Entities;

public class TimeSlot
{
    public int TimeSlotId { get; set; }
    public string Name { get; set; } = string.Empty;
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
