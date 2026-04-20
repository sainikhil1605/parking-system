using SmartParking.Domain.Enums;

namespace SmartParking.Application.DTOs.Slots;

public record SlotAvailabilityResponse(
    int SlotId,
    string SlotNumber,
    int LocationId,
    string LocationName,
    VehicleType VehicleType,
    bool IsAvailable);
