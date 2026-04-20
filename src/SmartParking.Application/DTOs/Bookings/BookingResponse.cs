using SmartParking.Domain.Enums;

namespace SmartParking.Application.DTOs.Bookings;

public record BookingResponse(
    int BookingId,
    string ReferenceCode,
    int SlotId,
    string SlotNumber,
    int LocationId,
    string LocationName,
    int TimeSlotId,
    string TimeSlotName,
    DateOnly BookingDate,
    BookingStatus Status,
    decimal TotalAmount,
    DateTime CreatedAt);
