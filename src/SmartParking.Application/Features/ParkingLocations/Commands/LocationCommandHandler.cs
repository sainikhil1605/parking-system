using MediatR;
using SmartParking.Application.Common.Interfaces;
using SmartParking.Application.DTOs.Locations;
using SmartParking.Domain.Entities;
using SmartParking.Domain.Enums;

namespace SmartParking.Application.Features.Locations;

public class LocationCommandHandler(
    ILocationRepository locationRepository,
    IUnitOfWork unitOfWork) :
    IRequestHandler<CreateLocationCommand, LocationResponse>,
    IRequestHandler<UpdateLocationCommand, LocationResponse>,
    IRequestHandler<DeactivateLocationCommand, bool>
{
    public async Task<LocationResponse> Handle(CreateLocationCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;
        var location = new ParkingLocation
        {
            Name = request.Name,
            Address = request.Address,
            City = request.City,
            IsActive = true
        };

        await locationRepository.AddAsync(location, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Map(location);
    }

    public async Task<LocationResponse> Handle(UpdateLocationCommand command, CancellationToken cancellationToken)
    {
        var location = await locationRepository.GetByIdWithSlotsAsync(command.LocationId, cancellationToken);
        if (location is null)
        {
            throw new InvalidOperationException("Location not found.");
        }

        var request = command.Request;
        location.Name = request.Name;
        location.Address = request.Address;
        location.City = request.City;
        location.IsActive = request.IsActive;

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Map(location);
    }

    public async Task<bool> Handle(DeactivateLocationCommand command, CancellationToken cancellationToken)
    {
        var location = await locationRepository.GetByIdAsync(command.LocationId, cancellationToken);
        if (location is null)
        {
            throw new InvalidOperationException("Location not found.");
        }

        location.IsActive = false;
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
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
