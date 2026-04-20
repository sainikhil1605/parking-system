using System.ComponentModel.DataAnnotations;
using MediatR;
using SmartParking.Application.DTOs.Users;

namespace SmartParking.Application.Features.Profile;

public record ChangePasswordCommand(
    [property: Range(1, int.MaxValue)] int UserId,
    [property: Required] ChangePasswordRequest Request) : IRequest<bool>;
