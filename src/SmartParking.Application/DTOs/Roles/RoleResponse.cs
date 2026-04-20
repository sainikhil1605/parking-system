namespace SmartParking.Application.DTOs.Roles;

public record RoleResponse(
    int RoleId,
    string RoleName,
    string? Description,
    int UserCount);
