using MediatR;
using SmartParking.Application.DTOs.Users;

namespace SmartParking.Application.Features.Profile;

public record GetProfileQuery(int UserId) : IRequest<UserResponse>;
