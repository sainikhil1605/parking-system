using MediatR;
using SmartParking.Application.Common.Interfaces;
using SmartParking.Application.DTOs.Slots;
using SmartParking.Domain.Entities;
using SmartParking.Domain.Enums;

namespace SmartParking.Application.Features.Slots;

public class SlotCommandHandler(
    ISlotRepository slotRepository,
    ILocationRepository locationRepository,
    IUnitOfWork unitOfWork) :
    IRequestHandler<CreateSlotCommand, SlotAvailabilityResponse>,
    IRequestHandler<UpdateSlotCommand, SlotResponse>,
    IRequestHandler<DeactivateSlotCommand, bool>
{
    public async Task<SlotAvailabilityResponse> Handle(CreateSlotCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;
        var location = await locationRepository.GetActiveByIdAsync(request.LocationId, cancellationToken);
        if (location is null)
        {
            throw new InvalidOperationException("Location not found.");
        }

        var exists = await slotRepository.ExistsByLocationAndSlotNumberAsync(request.LocationId, request.SlotNumber, cancellationToken);
        if (exists)
        {
            throw new InvalidOperationException("Slot number already exists for this location.");
        }

        var slot = new ParkingSlot
        {
            LocationId = request.LocationId,
            SlotNumber = request.SlotNumber,
            VehicleType = request.VehicleType,
            Status = ParkingSlotStatus.Available,
            IsActive = true
        };

        await slotRepository.AddAsync(slot, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new SlotAvailabilityResponse(slot.SlotId, slot.SlotNumber, slot.LocationId, location.Name, slot.VehicleType, true);
    }

    public async Task<SlotResponse> Handle(UpdateSlotCommand command, CancellationToken cancellationToken)
    {
        var slot = await slotRepository.GetByIdWithLocationAsync(command.SlotId, cancellationToken);
        if (slot is null)
        {
            throw new InvalidOperationException("Slot not found.");
        }

        var request = command.Request;
        var duplicate = await slotRepository.ExistsByLocationAndSlotNumberExcludingIdAsync(command.SlotId, slot.LocationId, request.SlotNumber, cancellationToken);
        if (duplicate)
        {
            throw new InvalidOperationException("Slot number already exists for this location.");
        }

        slot.SlotNumber = request.SlotNumber;
        slot.VehicleType = request.VehicleType;
        slot.Status = request.Status;
        slot.IsActive = request.IsActive;

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return MapSlot(slot);
    }

    public async Task<bool> Handle(DeactivateSlotCommand command, CancellationToken cancellationToken)
    {
        var slot = await slotRepository.GetByIdAsync(command.SlotId, cancellationToken);
        if (slot is null)
        {
            throw new InvalidOperationException("Slot not found.");
        }

        slot.IsActive = false;
        slot.Status = ParkingSlotStatus.Inactive;
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static SlotResponse MapSlot(ParkingSlot slot) =>
        new(slot.SlotId, slot.SlotNumber, slot.LocationId, slot.Location?.Name ?? string.Empty, slot.VehicleType, slot.Status, slot.IsActive);
}
