using MediatR;
using SmartParking.Application.Common.Interfaces;
using SmartParking.Application.DTOs.Locations;
using SmartParking.Domain.Entities;
using SmartParking.Domain.Enums;

namespace SmartParking.Application.Features.Locations;

public class LocationQueryHandler(
    ILocationRepository locationRepository) :
    IRequestHandler<GetLocationsQuery, IReadOnlyCollection<LocationResponse>>,
    IRequestHandler<GetLocationByIdQuery, LocationResponse?>
{
    public async Task<IReadOnlyCollection<LocationResponse>> Handle(GetLocationsQuery query, CancellationToken cancellationToken)
    {
        var locations = await locationRepository.GetActiveWithSlotsAsync(query.City, cancellationToken);
        return locations.Select(x => new LocationResponse(
            x.LocationId,
            x.Name,
            x.Address,
            x.City,
            x.IsActive,
            x.ParkingSlots.Count(slot => slot.IsActive),
            x.ParkingSlots.Count(slot => slot.IsActive && slot.Status == ParkingSlotStatus.Available))).ToArray();
    }

    public async Task<LocationResponse?> Handle(GetLocationByIdQuery query, CancellationToken cancellationToken)
    {
        var location = await locationRepository.GetByIdWithSlotsAsync(query.LocationId, cancellationToken);
        return location is null ? null : Map(location);
    }

    private static LocationResponse Map(ParkingLocation location) =>
        new(
            location.LocationId,
            location.Name,
            location.Address,
            location.City,
            location.IsActive,
            location.ParkingSlots.Count(slot => slot.IsActive),
            location.ParkingSlots.Count(slot => slot.IsActive && slot.Status == ParkingSlotStatus.Available));
}
