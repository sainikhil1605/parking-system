using System.ComponentModel.DataAnnotations;
using MediatR;
using SmartParking.Application.DTOs.Roles;

namespace SmartParking.Application.Features.Admin;

public record CreateRoleCommand([property: Required] CreateRoleRequest Request) : IRequest<RoleResponse>;
