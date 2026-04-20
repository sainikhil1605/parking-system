using System.ComponentModel.DataAnnotations;
using SmartParking.Application.Common.Validation;
using SmartParking.Domain.Enums;

namespace SmartParking.Application.DTOs.Bookings;

public class CreateBookingRequest
{
    [Required]
    [Range(1, int.MaxValue)]
    public int SlotId { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int TimeSlotId { get; set; }

    [Required]
    [CurrentOrFutureDate]
    public DateOnly BookingDate { get; set; }

    [Required]
    public VehicleType VehicleType { get; set; }
}
