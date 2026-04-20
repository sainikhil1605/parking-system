using MediatR;
using SmartParking.Application.Common.Interfaces;
using SmartParking.Application.DTOs.Users;
using SmartParking.Domain.Entities;

namespace SmartParking.Application.Features.Profile;

public class ProfileQueryHandler(
    IUserRepository userRepository) :
    IRequestHandler<GetProfileQuery, UserResponse>
{
    public async Task<UserResponse> Handle(GetProfileQuery query, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdWithRoleAsync(query.UserId, cancellationToken);
        return user is null
            ? throw new InvalidOperationException("User not found.")
            : MapUser(user);
    }

    private static UserResponse MapUser(User user) =>
        new(user.UserId, user.FullName, user.Email, user.PhoneNumber, user.RoleId, user.Role?.RoleName ?? string.Empty, user.IsActive, user.CreatedAt);
}
