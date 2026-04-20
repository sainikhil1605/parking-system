using MediatR;
using SmartParking.Application.Common.Interfaces;
using SmartParking.Application.DTOs.Users;

namespace SmartParking.Application.Features.Admin;

public class UserCommandHandler(
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    IUnitOfWork unitOfWork) :
    IRequestHandler<UpdateUserCommand, UserResponse>
{
    public async Task<UserResponse> Handle(UpdateUserCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;
        var user = await userRepository.GetByIdWithRoleAsync(command.UserId, cancellationToken);
        if (user is null)
        {
            throw new InvalidOperationException("User not found.");
        }

        var role = await roleRepository.GetByIdAsync(request.RoleId, cancellationToken);
        if (role is null)
        {
            throw new InvalidOperationException("Role not found.");
        }

        user.FullName = request.FullName;
        user.PhoneNumber = request.PhoneNumber;
        user.RoleId = request.RoleId;
        user.Role = role;
        user.IsActive = request.IsActive;

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return MapUser(user);
    }

    private static UserResponse MapUser(Domain.Entities.User user) =>
        new(user.UserId, user.FullName, user.Email, user.PhoneNumber, user.RoleId, user.Role?.RoleName ?? string.Empty, user.IsActive, user.CreatedAt);
}
