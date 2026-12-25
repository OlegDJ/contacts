using System.ComponentModel.DataAnnotations;

namespace Contacts.Dtos.Validation;

[AttributeUsage(AttributeTargets.Property)]
public class NotFutureDateAttribute : ValidationAttribute
{
    public NotFutureDateAttribute() : base("The {0} field must not be in the future.") { }

    public override bool IsValid(object? value) =>
        value is not DateOnly date || date <= DateOnly.FromDateTime(DateTime.Today);
}
