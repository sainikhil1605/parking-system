using System.ComponentModel.DataAnnotations;

namespace SmartParking.Application.DTOs.Users;

public class UpdateUserRequest
{
    [Required]
    [MinLength(2)]
    [MaxLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [Phone]
    [MaxLength(20)]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    [Range(1, int.MaxValue)]
    public int RoleId { get; set; }

    public bool IsActive { get; set; } = true;
}
