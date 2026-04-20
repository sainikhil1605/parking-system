using MediatR;
using SmartParking.Application.Common.Interfaces;
using SmartParking.Application.DTOs.Slots;
using SmartParking.Domain.Entities;

namespace SmartParking.Application.Features.Slots;

public class SlotQueryHandler(
    ISlotRepository slotRepository,
    IBookingRepository bookingRepository) :
    IRequestHandler<GetSlotsQuery, IReadOnlyCollection<SlotResponse>>,
    IRequestHandler<GetSlotByIdQuery, SlotResponse?>,
    IRequestHandler<GetSlotAvailabilityQuery, IReadOnlyCollection<SlotAvailabilityResponse>>
{
    public async Task<IReadOnlyCollection<SlotResponse>> Handle(GetSlotsQuery query, CancellationToken cancellationToken)
    {
        var slots = await slotRepository.GetAllWithLocationAsync(query.LocationId, cancellationToken);
        return slots.Select(MapSlot).ToArray();
    }

    public async Task<SlotResponse?> Handle(GetSlotByIdQuery query, CancellationToken cancellationToken)
    {
        var slot = await slotRepository.GetByIdWithLocationAsync(query.SlotId, cancellationToken);
        return slot is null ? null : MapSlot(slot);
    }

    public async Task<IReadOnlyCollection<SlotAvailabilityResponse>> Handle(GetSlotAvailabilityQuery query, CancellationToken cancellationToken)
    {
        var slots = await slotRepository.GetAvailableByLocationAndVehicleAsync(query.LocationId, query.VehicleType, cancellationToken);
        var bookedSlotIds = await bookingRepository.GetBookedSlotIdsAsync(query.BookingDate, query.TimeSlotId, cancellationToken);

        return slots
            .Select(x => new SlotAvailabilityResponse(x.SlotId, x.SlotNumber, x.LocationId, x.Location!.Name, x.VehicleType, !bookedSlotIds.Contains(x.SlotId)))
            .Where(x => x.IsAvailable)
            .ToArray();
    }

    private static SlotResponse MapSlot(ParkingSlot slot) =>
        new(slot.SlotId, slot.SlotNumber, slot.LocationId, slot.Location?.Name ?? string.Empty, slot.VehicleType, slot.Status, slot.IsActive);
}
