namespace SmartParking.Domain.Entities;

public class ParkingLocation
{
    public int LocationId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;

    public ICollection<ParkingSlot> ParkingSlots { get; set; } = new List<ParkingSlot>();
}
