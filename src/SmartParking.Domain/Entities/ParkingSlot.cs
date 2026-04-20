using SmartParking.Domain.Enums;

namespace SmartParking.Domain.Entities;

public class ParkingSlot
{
    public int SlotId { get; set; }
    public int LocationId { get; set; }
    public string SlotNumber { get; set; } = string.Empty;
    public VehicleType VehicleType { get; set; }
    public ParkingSlotStatus Status { get; set; } = ParkingSlotStatus.Available;
    public bool IsActive { get; set; } = true;

    public ParkingLocation? Location { get; set; }
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
