using Microsoft.AspNetCore.Identity;
using MediatR;
using SmartParking.Application.Common.Interfaces;
using SmartParking.Application.DTOs.Users;
using SmartParking.Domain.Entities;

namespace SmartParking.Application.Features.Profile;

public class ProfileCommandHandler(
    IUserRepository userRepository,
    IUnitOfWork unitOfWork,
    IPasswordHasher<User> passwordHasher) :
    IRequestHandler<UpdateProfileCommand, UserResponse>,
    IRequestHandler<ChangePasswordCommand, bool>
{
    public async Task<UserResponse> Handle(UpdateProfileCommand command, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdWithRoleAsync(command.UserId, cancellationToken);
        if (user is null)
        {
            throw new InvalidOperationException("User not found.");
        }

        var request = command.Request;
        user.FullName = request.FullName;
        user.PhoneNumber = request.PhoneNumber;
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return MapUser(user);
    }

    public async Task<bool> Handle(ChangePasswordCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;
        var user = await userRepository.GetByIdAsync(command.UserId, cancellationToken);
        if (user is null)
        {
            throw new InvalidOperationException("User not found.");
        }

        var verification = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.CurrentPassword);
        if (verification == PasswordVerificationResult.Failed)
        {
            throw new InvalidOperationException("Current password is invalid.");
        }

        user.PasswordHash = passwordHasher.HashPassword(user, request.NewPassword);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static UserResponse MapUser(User user) =>
        new(user.UserId, user.FullName, user.Email, user.PhoneNumber, user.RoleId, user.Role?.RoleName ?? string.Empty, user.IsActive, user.CreatedAt);
}
