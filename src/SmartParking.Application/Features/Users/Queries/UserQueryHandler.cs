using MediatR;
using SmartParking.Application.Common.Interfaces;
using SmartParking.Application.DTOs.Users;

namespace SmartParking.Application.Features.Admin;

public class UserQueryHandler(
    IUserRepository userRepository) :
    IRequestHandler<GetUsersQuery, IReadOnlyCollection<UserResponse>>,
    IRequestHandler<GetUserByIdQuery, UserResponse?>
{
    public async Task<IReadOnlyCollection<UserResponse>> Handle(GetUsersQuery query, CancellationToken cancellationToken)
    {
        var users = await userRepository.GetAllWithRoleAsync(cancellationToken);
        return users.Select(MapUser).ToArray();
    }

    public async Task<UserResponse?> Handle(GetUserByIdQuery query, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdWithRoleAsync(query.UserId, cancellationToken);
        return user is null ? null : MapUser(user);
    }

    private static UserResponse MapUser(Domain.Entities.User user) =>
        new(user.UserId, user.FullName, user.Email, user.PhoneNumber, user.RoleId, user.Role?.RoleName ?? string.Empty, user.IsActive, user.CreatedAt);
}
