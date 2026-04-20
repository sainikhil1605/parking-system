using MediatR;
using SmartParking.Application.DTOs.Users;

namespace SmartParking.Application.Features.Admin;

public record GetUserByIdQuery(int UserId) : IRequest<UserResponse?>;
