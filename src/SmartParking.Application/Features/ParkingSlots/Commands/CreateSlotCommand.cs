using System.ComponentModel.DataAnnotations;
using MediatR;
using SmartParking.Application.DTOs.Slots;

namespace SmartParking.Application.Features.Slots;

public record CreateSlotCommand([property: Required] CreateSlotRequest Request) : IRequest<SlotAvailabilityResponse>;
