using System.ComponentModel.DataAnnotations;
using MediatR;

namespace SmartParking.Application.Features.Slots;

public record DeactivateSlotCommand([property: Range(1, int.MaxValue)] int SlotId) : IRequest<bool>;
