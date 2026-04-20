using System.ComponentModel.DataAnnotations;
using SmartParking.Domain.Enums;

namespace SmartParking.Application.DTOs.Slots;

public class UpdateSlotRequest
{
    [Required]
    [MinLength(1)]
    [MaxLength(30)]
    public string SlotNumber { get; set; } = string.Empty;

    [Required]
    public VehicleType VehicleType { get; set; }

    [Required]
    public ParkingSlotStatus Status { get; set; }

    public bool IsActive { get; set; } = true;
}
