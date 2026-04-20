using System.ComponentModel.DataAnnotations;
using MediatR;
using SmartParking.Application.DTOs.Users;

namespace SmartParking.Application.Features.Admin;

public record UpdateUserCommand(
    [property: Range(1, int.MaxValue)] int UserId,
    [property: Required] UpdateUserRequest Request) : IRequest<UserResponse>;
