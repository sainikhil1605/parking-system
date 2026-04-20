using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartParking.Application.DTOs.Users;
using SmartParking.Application.Features.Admin;

namespace SmartParking.Api.Controllers;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/users")]
public class UsersController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [HttpGet("/api/admin/users")]
    public async Task<ActionResult<IReadOnlyCollection<UserResponse>>> GetUsers(CancellationToken cancellationToken)
    {
        return Ok(await mediator.Send(new GetUsersQuery(), cancellationToken));
    }

    [HttpGet("{userId:int}")]
    [HttpGet("/api/admin/users/{userId:int}")]
    public async Task<ActionResult<UserResponse>> GetUser(int userId, CancellationToken cancellationToken)
    {
        var user = await mediator.Send(new GetUserByIdQuery(userId), cancellationToken);
        return user is null ? NotFound() : Ok(user);
    }

    [HttpPut("{userId:int}")]
    [HttpPut("/api/admin/users/{userId:int}")]
    public async Task<ActionResult<UserResponse>> UpdateUser(int userId, UpdateUserRequest request, CancellationToken cancellationToken)
    {
        return Ok(await mediator.Send(new UpdateUserCommand(userId, request), cancellationToken));
    }
}
