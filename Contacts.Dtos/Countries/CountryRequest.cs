using System.ComponentModel.DataAnnotations;

namespace Contacts.Dtos.Countries;

public abstract record CountryRequest
{
    [Required]
    [StringLength(100)]
    public required string Name { get; init; }

    // TODO: Fix regex validation.
    [StringLength(5)]
    [RegularExpression(@"^\+[1-9][0-9]{0,3}\z")]
    public string? PhoneCode { get; init; }
}
