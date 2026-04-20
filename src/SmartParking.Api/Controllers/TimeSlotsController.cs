using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartParking.Application.DTOs.Admin;
using SmartParking.Application.Features.Admin;
using SmartParking.Domain.Entities;

namespace SmartParking.Api.Controllers;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/time-slots")]
public class TimeSlotsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [HttpGet("/api/admin/time-slots")]
    public async Task<ActionResult<IReadOnlyCollection<TimeSlot>>> GetTimeSlots(CancellationToken cancellationToken)
    {
        return Ok(await mediator.Send(new GetTimeSlotsQuery(), cancellationToken));
    }

    [HttpGet("{timeSlotId:int}")]
    [HttpGet("/api/admin/time-slots/{timeSlotId:int}")]
    public async Task<ActionResult<TimeSlot>> GetTimeSlot(int timeSlotId, CancellationToken cancellationToken)
    {
        var timeSlot = await mediator.Send(new GetTimeSlotByIdQuery(timeSlotId), cancellationToken);
        return timeSlot is null ? NotFound() : Ok(timeSlot);
    }

    [HttpPost]
    [HttpPost("/api/admin/time-slots")]
    public async Task<ActionResult<TimeSlot>> CreateTimeSlot(CreateTimeSlotRequest request, CancellationToken cancellationToken)
    {
        return Ok(await mediator.Send(new CreateTimeSlotCommand(request), cancellationToken));
    }

    [HttpPut("{timeSlotId:int}")]
    [HttpPut("/api/admin/time-slots/{timeSlotId:int}")]
    public async Task<ActionResult<TimeSlot>> UpdateTimeSlot(int timeSlotId, UpdateTimeSlotRequest request, CancellationToken cancellationToken)
    {
        return Ok(await mediator.Send(new UpdateTimeSlotCommand(timeSlotId, request), cancellationToken));
    }

    [HttpDelete("{timeSlotId:int}")]
    [HttpDelete("/api/admin/time-slots/{timeSlotId:int}")]
    public async Task<IActionResult> DeleteTimeSlot(int timeSlotId, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteTimeSlotCommand(timeSlotId), cancellationToken);
        return NoContent();
    }
}
