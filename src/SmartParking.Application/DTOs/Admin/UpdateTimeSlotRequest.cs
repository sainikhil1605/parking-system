using System.ComponentModel.DataAnnotations;

namespace SmartParking.Application.DTOs.Admin;

public class UpdateTimeSlotRequest : IValidatableObject
{
    [Required]
    [MaxLength(60)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public TimeOnly StartTime { get; set; }

    [Required]
    public TimeOnly EndTime { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndTime <= StartTime)
        {
            yield return new ValidationResult("End time must be greater than start time.", [nameof(EndTime)]);
        }
    }
}
