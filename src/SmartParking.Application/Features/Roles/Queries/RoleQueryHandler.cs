using MediatR;
using SmartParking.Application.Common.Interfaces;
using SmartParking.Application.DTOs.Roles;

namespace SmartParking.Application.Features.Admin;

public class RoleQueryHandler(
    IRoleRepository roleRepository) :
    IRequestHandler<GetRolesQuery, IReadOnlyCollection<RoleResponse>>
{
    public async Task<IReadOnlyCollection<RoleResponse>> Handle(GetRolesQuery query, CancellationToken cancellationToken)
    {
        var roles = await roleRepository.GetAllWithUsersAsync(cancellationToken);
        return roles.Select(x => new RoleResponse(x.RoleId, x.RoleName, x.Description, x.Users.Count)).ToArray();
    }
}
