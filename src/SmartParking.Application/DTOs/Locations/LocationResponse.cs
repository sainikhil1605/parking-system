namespace SmartParking.Application.DTOs.Locations;

public record LocationResponse(
    int LocationId,
    string Name,
    string Address,
    string City,
    bool IsActive,
    int TotalSlots,
    int AvailableSlots);
