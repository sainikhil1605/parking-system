using System.ComponentModel.DataAnnotations;

namespace SmartParking.Application.DTOs.Locations;

public class UpdateLocationRequest
{
    [Required]
    [MinLength(2)]
    [MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MinLength(5)]
    [MaxLength(200)]
    public string Address { get; set; } = string.Empty;

    [Required]
    [MinLength(2)]
    [MaxLength(80)]
    public string City { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}
