using System.ComponentModel.DataAnnotations;
using MediatR;
using SmartParking.Application.DTOs.Locations;

namespace SmartParking.Application.Features.Locations;

public record UpdateLocationCommand(
    [property: Range(1, int.MaxValue)] int LocationId,
    [property: Required] UpdateLocationRequest Request) : IRequest<LocationResponse>;
