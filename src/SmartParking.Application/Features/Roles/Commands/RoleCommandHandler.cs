using MediatR;
using SmartParking.Application.Common.Interfaces;
using SmartParking.Application.DTOs.Roles;
using SmartParking.Domain.Entities;

namespace SmartParking.Application.Features.Admin;

public class RoleCommandHandler(
    IRoleRepository roleRepository,
    IUnitOfWork unitOfWork) :
    IRequestHandler<CreateRoleCommand, RoleResponse>,
    IRequestHandler<UpdateRoleCommand, RoleResponse>
{
    public async Task<RoleResponse> Handle(CreateRoleCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;
        var exists = await roleRepository.ExistsByNameAsync(request.RoleName, cancellationToken);
        if (exists)
        {
            throw new InvalidOperationException("A role with this name already exists.");
        }

        var role = new Role
        {
            RoleName = request.RoleName,
            Description = request.Description
        };

        await roleRepository.AddAsync(role, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new RoleResponse(role.RoleId, role.RoleName, role.Description, 0);
    }

    public async Task<RoleResponse> Handle(UpdateRoleCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;
        var role = await roleRepository.GetByIdWithUsersAsync(command.RoleId, cancellationToken);
        if (role is null)
        {
            throw new InvalidOperationException("Role not found.");
        }

        var exists = await roleRepository.ExistsByNameExcludingIdAsync(command.RoleId, request.RoleName, cancellationToken);
        if (exists)
        {
            throw new InvalidOperationException("A role with this name already exists.");
        }

        role.RoleName = request.RoleName;
        role.Description = request.Description;
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new RoleResponse(role.RoleId, role.RoleName, role.Description, role.Users.Count);
    }
}
