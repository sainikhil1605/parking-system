using Microsoft.AspNetCore.Identity;
using MediatR;
using SmartParking.Application.Common.Interfaces;
using SmartParking.Application.DTOs.Auth;
using SmartParking.Domain.Entities;

namespace SmartParking.Application.Features.Auth;

public class AuthCommandHandler(
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    IUnitOfWork unitOfWork,
    IPasswordHasher<User> passwordHasher,
    IJwtTokenGenerator jwtTokenGenerator) :
    IRequestHandler<RegisterCommand, AuthResponse>,
    IRequestHandler<LoginCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(RegisterCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var existingUser = await userRepository.ExistsByEmailAsync(normalizedEmail, cancellationToken);
        if (existingUser)
        {
            throw new InvalidOperationException("A user with this email already exists.");
        }

        var role = await roleRepository.GetByNameAsync(request.RoleName, cancellationToken);
        if (role is null)
        {
            throw new InvalidOperationException("Selected role does not exist.");
        }

        var user = new User
        {
            FullName = request.FullName,
            Email = normalizedEmail,
            PhoneNumber = request.PhoneNumber,
            RoleId = role.RoleId,
            Role = role,
            IsActive = true
        };

        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);

        await userRepository.AddAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return jwtTokenGenerator.GenerateToken(user);
    }

    public async Task<AuthResponse> Handle(LoginCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;
        var user = await userRepository.GetByEmailWithRoleAsync(request.Email.Trim().ToLowerInvariant(), cancellationToken);
        if (user is null || !user.IsActive)
        {
            throw new InvalidOperationException("Invalid credentials.");
        }

        var result = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed)
        {
            throw new InvalidOperationException("Invalid credentials.");
        }

        return jwtTokenGenerator.GenerateToken(user);
    }
}
