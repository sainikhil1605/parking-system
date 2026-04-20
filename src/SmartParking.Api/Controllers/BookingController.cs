using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartParking.Application.DTOs.Bookings;
using SmartParking.Application.Features.Bookings;

namespace SmartParking.Api.Controllers;

[ApiController]
[Route("api/bookings")]
[Authorize]
public class BookingController(IMediator mediator) : ControllerBase
{
    [HttpGet("me")]
    public async Task<ActionResult<IReadOnlyCollection<BookingResponse>>> GetMyBookings(CancellationToken cancellationToken)
    {
        return Ok(await mediator.Send(new GetMyBookingsQuery(GetCurrentUserId()), cancellationToken));
    }

    [HttpGet("me/{bookingId:int}")]
    public async Task<ActionResult<BookingResponse>> GetMyBooking(int bookingId, CancellationToken cancellationToken)
    {
        var booking = await mediator.Send(new GetMyBookingByIdQuery(bookingId, GetCurrentUserId()), cancellationToken);
        return booking is null ? NotFound() : Ok(booking);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IReadOnlyCollection<BookingResponse>>> GetAllBookings(CancellationToken cancellationToken)
    {
        return Ok(await mediator.Send(new GetAllBookingsQuery(), cancellationToken));
    }

    [HttpGet("{bookingId:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<BookingResponse>> GetBooking(int bookingId, CancellationToken cancellationToken)
    {
        var booking = await mediator.Send(new GetBookingByIdQuery(bookingId), cancellationToken);
        return booking is null ? NotFound() : Ok(booking);
    }

    [HttpPost]
    [Authorize(Roles = "Customer,Admin")]
    public async Task<ActionResult<BookingResponse>> CreateBooking(CreateBookingRequest request, CancellationToken cancellationToken)
    {
        return Ok(await mediator.Send(new CreateBookingCommand(GetCurrentUserId(), request), cancellationToken));
    }

    [HttpPost("{bookingId:int}/cancel")]
    [Authorize(Roles = "Customer,Admin")]
    public async Task<ActionResult<BookingResponse>> CancelBooking(int bookingId, CancellationToken cancellationToken)
    {
        return Ok(await mediator.Send(new CancelBookingCommand(bookingId, GetCurrentUserId()), cancellationToken));
    }

    [HttpPost("{bookingId:int}/admin-cancel")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<BookingResponse>> AdminCancelBooking(int bookingId, CancellationToken cancellationToken)
    {
        return Ok(await mediator.Send(new AdminCancelBookingCommand(bookingId), cancellationToken));
    }

    private int GetCurrentUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
