using System.ComponentModel.DataAnnotations;
using MediatR;

namespace SmartParking.Application.Features.Locations;

public record DeactivateLocationCommand([property: Range(1, int.MaxValue)] int LocationId) : IRequest<bool>;
