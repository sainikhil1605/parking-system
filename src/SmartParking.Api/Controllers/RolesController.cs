using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartParking.Application.DTOs.Roles;
using SmartParking.Application.Features.Admin;

namespace SmartParking.Api.Controllers;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/roles")]
public class RolesController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [HttpGet("/api/admin/roles")]
    public async Task<ActionResult<IReadOnlyCollection<RoleResponse>>> GetRoles(CancellationToken cancellationToken)
    {
        return Ok(await mediator.Send(new GetRolesQuery(), cancellationToken));
    }

    [HttpPost]
    [HttpPost("/api/admin/roles")]
    public async Task<ActionResult<RoleResponse>> CreateRole(CreateRoleRequest request, CancellationToken cancellationToken)
    {
        return Ok(await mediator.Send(new CreateRoleCommand(request), cancellationToken));
    }

    [HttpPut("{roleId:int}")]
    [HttpPut("/api/admin/roles/{roleId:int}")]
    public async Task<ActionResult<RoleResponse>> UpdateRole(int roleId, UpdateRoleRequest request, CancellationToken cancellationToken)
    {
        return Ok(await mediator.Send(new UpdateRoleCommand(roleId, request), cancellationToken));
    }
}
