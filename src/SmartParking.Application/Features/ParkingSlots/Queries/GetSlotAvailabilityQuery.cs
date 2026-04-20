using MediatR;
using SmartParking.Application.DTOs.Slots;
using SmartParking.Domain.Enums;

namespace SmartParking.Application.Features.Slots;

public record GetSlotAvailabilityQuery(int LocationId, DateOnly BookingDate, int TimeSlotId, VehicleType VehicleType) : IRequest<IReadOnlyCollection<SlotAvailabilityResponse>>;
