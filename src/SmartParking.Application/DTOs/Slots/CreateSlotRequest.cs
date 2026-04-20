using System.ComponentModel.DataAnnotations;
using SmartParking.Domain.Enums;

namespace SmartParking.Application.DTOs.Slots;

public class CreateSlotRequest
{
    [Required]
    [Range(1, int.MaxValue)]
    public int LocationId { get; set; }

    [Required]
    [MinLength(1)]
    [MaxLength(30)]
    public string SlotNumber { get; set; } = string.Empty;

    [Required]
    public VehicleType VehicleType { get; set; }
}
