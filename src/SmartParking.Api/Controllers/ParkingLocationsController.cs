using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartParking.Application.DTOs.Locations;
using SmartParking.Application.Features.Locations;

namespace SmartParking.Api.Controllers;

[ApiController]
[Route("api/parking-locations")]
public class ParkingLocationsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [HttpGet("/api/locations")]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyCollection<LocationResponse>>> GetLocations([FromQuery] string? city, CancellationToken cancellationToken)
    {
        return Ok(await mediator.Send(new GetLocationsQuery(city), cancellationToken));
    }

    [HttpGet("{locationId:int}")]
    [HttpGet("/api/locations/{locationId:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<LocationResponse>> GetLocation(int locationId, CancellationToken cancellationToken)
    {
        var location = await mediator.Send(new GetLocationByIdQuery(locationId), cancellationToken);
        return location is null ? NotFound() : Ok(location);
    }

    [HttpPost]
    [HttpPost("/api/locations")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<LocationResponse>> CreateLocation(CreateLocationRequest request, CancellationToken cancellationToken)
    {
        var response = await mediator.Send(new CreateLocationCommand(request), cancellationToken);
        return CreatedAtAction(nameof(GetLocation), new { locationId = response.LocationId }, response);
    }

    [HttpPut("{locationId:int}")]
    [HttpPut("/api/locations/{locationId:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<LocationResponse>> UpdateLocation(int locationId, UpdateLocationRequest request, CancellationToken cancellationToken)
    {
        return Ok(await mediator.Send(new UpdateLocationCommand(locationId, request), cancellationToken));
    }

    [HttpDelete("{locationId:int}")]
    [HttpDelete("/api/locations/{locationId:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeactivateLocation(int locationId, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeactivateLocationCommand(locationId), cancellationToken);
        return NoContent();
    }
}
