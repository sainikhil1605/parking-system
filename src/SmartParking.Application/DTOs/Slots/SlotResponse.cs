using SmartParking.Domain.Enums;

namespace SmartParking.Application.DTOs.Slots;

public record SlotResponse(
    int SlotId,
    string SlotNumber,
    int LocationId,
    string LocationName,
    VehicleType VehicleType,
    ParkingSlotStatus Status,
    bool IsActive);
