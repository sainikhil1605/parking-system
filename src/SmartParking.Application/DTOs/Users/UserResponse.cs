namespace SmartParking.Application.DTOs.Users;

public record UserResponse(
    int UserId,
    string FullName,
    string Email,
    string PhoneNumber,
    int RoleId,
    string RoleName,
    bool IsActive,
    DateTime CreatedAt);
