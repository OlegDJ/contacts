using System.ComponentModel.DataAnnotations;

namespace Contacts.Dtos.Validation;

public static class ValidationHelper
{
    public static void ValidateModel(object model)
    {
        ArgumentNullException.ThrowIfNull(model);

        ValidationContext context = new(model);
        List<ValidationResult> results = [];

        if (!Validator.TryValidateObject(model, context, results, true))
        {
            string errorMessage = string.Join(" ", results.Select(r => r.ErrorMessage));
            throw new ArgumentException(errorMessage, nameof(model));
        }
    }
}
