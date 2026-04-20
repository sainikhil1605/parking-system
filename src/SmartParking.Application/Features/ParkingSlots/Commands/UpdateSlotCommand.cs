using System.ComponentModel.DataAnnotations;
using MediatR;
using SmartParking.Application.DTOs.Slots;

namespace SmartParking.Application.Features.Slots;

public record UpdateSlotCommand(
    [property: Range(1, int.MaxValue)] int SlotId,
    [property: Required] UpdateSlotRequest Request) : IRequest<SlotResponse>;
