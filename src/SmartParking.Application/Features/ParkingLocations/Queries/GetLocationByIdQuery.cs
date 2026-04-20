using MediatR;
using SmartParking.Application.DTOs.Locations;

namespace SmartParking.Application.Features.Locations;

public record GetLocationByIdQuery(int LocationId) : IRequest<LocationResponse?>;
