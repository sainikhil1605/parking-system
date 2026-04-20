using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartParking.Application.DTOs.EntryExit;
using SmartParking.Application.Features.EntryExit;

namespace SmartParking.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class EntryExitController(IMediator mediator) : ControllerBase
{
    [HttpPost("check-in")]
    public async Task<ActionResult<EntryExitResponse>> CheckIn(CheckInRequest request, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await mediator.Send(new CheckInCommand(GetCurrentUserId(), request), cancellationToken));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("check-out")]
    public async Task<ActionResult<EntryExitResponse>> CheckOut(CheckOutRequest request, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await mediator.Send(new CheckOutCommand(GetCurrentUserId(), request), cancellationToken));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    private int GetCurrentUserId()
    {
        return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }
}
