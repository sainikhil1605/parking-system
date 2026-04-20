using MediatR;
using SmartParking.Application.DTOs.Roles;

namespace SmartParking.Application.Features.Admin;

public record GetRolesQuery() : IRequest<IReadOnlyCollection<RoleResponse>>;
