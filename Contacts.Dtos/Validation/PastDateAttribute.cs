using System.ComponentModel.DataAnnotations;

namespace Contacts.Dtos.Validation;

[AttributeUsage(AttributeTargets.Property)]
public class PastDateAttribute : ValidationAttribute
{
    public PastDateAttribute() : base("The {0} field must not be in the future.") { }

    public override bool IsValid(object? value)
    {
        return value is not DateOnly date || date <= DateOnly.FromDateTime(DateTime.Today);
    }
}
