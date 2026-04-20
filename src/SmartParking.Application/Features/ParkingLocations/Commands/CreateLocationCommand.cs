using System.ComponentModel.DataAnnotations;
using MediatR;
using SmartParking.Application.DTOs.Locations;

namespace SmartParking.Application.Features.Locations;

public record CreateLocationCommand([property: Required] CreateLocationRequest Request) : IRequest<LocationResponse>;
