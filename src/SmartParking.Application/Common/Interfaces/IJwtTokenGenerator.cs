using SmartParking.Application.DTOs.Auth;
using SmartParking.Domain.Entities;

namespace SmartParking.Application.Common.Interfaces;

public interface IJwtTokenGenerator
{
    AuthResponse GenerateToken(User user);
}
