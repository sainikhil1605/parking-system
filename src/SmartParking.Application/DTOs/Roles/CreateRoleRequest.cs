using System.ComponentModel.DataAnnotations;

namespace SmartParking.Application.DTOs.Roles;

public class CreateRoleRequest
{
    [Required]
    [MinLength(2)]
    [MaxLength(50)]
    public string RoleName { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Description { get; set; }
}
