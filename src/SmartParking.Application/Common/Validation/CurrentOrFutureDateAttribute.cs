using System.ComponentModel.DataAnnotations;

namespace SmartParking.Application.Common.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public sealed class CurrentOrFutureDateAttribute : ValidationAttribute
{
    public CurrentOrFutureDateAttribute() : base("The {0} field must be today or a future date.")
    {
    }

    public override bool IsValid(object? value)
    {
        return value is null || value is DateOnly date && date >= DateOnly.FromDateTime(DateTime.Today);
    }
}
