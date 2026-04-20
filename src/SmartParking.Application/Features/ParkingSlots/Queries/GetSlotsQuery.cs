using MediatR;
using SmartParking.Application.DTOs.Slots;

namespace SmartParking.Application.Features.Slots;

public record GetSlotsQuery(int? LocationId) : IRequest<IReadOnlyCollection<SlotResponse>>;
