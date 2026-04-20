using MediatR;
using SmartParking.Application.DTOs.Locations;

namespace SmartParking.Application.Features.Locations;

public record GetLocationsQuery(string? City) : IRequest<IReadOnlyCollection<LocationResponse>>;
