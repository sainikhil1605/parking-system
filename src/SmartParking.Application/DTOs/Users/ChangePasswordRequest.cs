using System.ComponentModel.DataAnnotations;

namespace SmartParking.Application.DTOs.Users;

public class ChangePasswordRequest : IValidatableObject
{
    [Required]
    [MinLength(8)]
    [MaxLength(100)]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required]
    [MinLength(8)]
    [MaxLength(100)]
    public string NewPassword { get; set; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!string.IsNullOrWhiteSpace(CurrentPassword)
            && string.Equals(CurrentPassword, NewPassword, StringComparison.Ordinal))
        {
            yield return new ValidationResult("New password must be different from current password.", [nameof(NewPassword)]);
        }
    }
}
