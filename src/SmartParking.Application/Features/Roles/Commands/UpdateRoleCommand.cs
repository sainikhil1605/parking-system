using System.ComponentModel.DataAnnotations;
using MediatR;
using SmartParking.Application.DTOs.Roles;

namespace SmartParking.Application.Features.Admin;

public record UpdateRoleCommand(
    [property: Range(1, int.MaxValue)] int RoleId,
    [property: Required] UpdateRoleRequest Request) : IRequest<RoleResponse>;
