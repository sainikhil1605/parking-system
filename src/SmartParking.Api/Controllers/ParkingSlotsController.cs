using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartParking.Application.DTOs.Slots;
using SmartParking.Application.Features.Slots;
using SmartParking.Domain.Enums;

namespace SmartParking.Api.Controllers;

[ApiController]
[Route("api/parking-slots")]
public class ParkingSlotsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [HttpGet("/api/slots")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IReadOnlyCollection<SlotResponse>>> GetSlots([FromQuery] int? locationId, CancellationToken cancellationToken)
    {
        return Ok(await mediator.Send(new GetSlotsQuery(locationId), cancellationToken));
    }

    [HttpGet("{slotId:int}")]
    [HttpGet("/api/slots/{slotId:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<SlotResponse>> GetSlot(int slotId, CancellationToken cancellationToken)
    {
        var slot = await mediator.Send(new GetSlotByIdQuery(slotId), cancellationToken);
        return slot is null ? NotFound() : Ok(slot);
    }

    [HttpGet("availability")]
    [HttpGet("/api/slots/availability")]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyCollection<SlotAvailabilityResponse>>> GetAvailability(
        [FromQuery] int locationId,
        [FromQuery] DateOnly bookingDate,
        [FromQuery] int timeSlotId,
        [FromQuery] VehicleType vehicleType,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetSlotAvailabilityQuery(locationId, bookingDate, timeSlotId, vehicleType), cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    [HttpPost("/api/slots")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<SlotAvailabilityResponse>> CreateSlot(CreateSlotRequest request, CancellationToken cancellationToken)
    {
        return Ok(await mediator.Send(new CreateSlotCommand(request), cancellationToken));
    }

    [HttpPut("{slotId:int}")]
    [HttpPut("/api/slots/{slotId:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<SlotResponse>> UpdateSlot(int slotId, UpdateSlotRequest request, CancellationToken cancellationToken)
    {
        return Ok(await mediator.Send(new UpdateSlotCommand(slotId, request), cancellationToken));
    }

    [HttpDelete("{slotId:int}")]
    [HttpDelete("/api/slots/{slotId:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeactivateSlot(int slotId, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeactivateSlotCommand(slotId), cancellationToken);
        return NoContent();
    }
}
