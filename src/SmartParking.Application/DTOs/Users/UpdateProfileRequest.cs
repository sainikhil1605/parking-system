using System.ComponentModel.DataAnnotations;

namespace SmartParking.Application.DTOs.Users;

public class UpdateProfileRequest
{
    [Required]
    [MinLength(2)]
    [MaxLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [Phone]
    [MaxLength(20)]
    public string PhoneNumber { get; set; } = string.Empty;
}
