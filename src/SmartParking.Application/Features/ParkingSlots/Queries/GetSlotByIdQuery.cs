using MediatR;
using SmartParking.Application.DTOs.Slots;

namespace SmartParking.Application.Features.Slots;

public record GetSlotByIdQuery(int SlotId) : IRequest<SlotResponse?>;
