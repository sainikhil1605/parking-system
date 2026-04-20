using System.ComponentModel.DataAnnotations;
using MediatR;

namespace SmartParking.Application.Features.Admin;

public record DeleteTimeSlotCommand([property: Range(1, int.MaxValue)] int TimeSlotId) : IRequest<bool>;
