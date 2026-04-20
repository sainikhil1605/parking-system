namespace SmartParking.Application.DTOs.Auth;

public record AuthResponse(
    string Token,
    DateTime ExpiresAtUtc,
    int UserId,
    string FullName,
    string Email,
    string Role);
