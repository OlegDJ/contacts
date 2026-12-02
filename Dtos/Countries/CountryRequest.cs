using System.ComponentModel.DataAnnotations;

namespace Contacts.Dtos.Countries;

public abstract record CountryRequest
{
    [Required]
    [StringLength(100)]
    public string Name { get; init; } = string.Empty;

    [StringLength(5)]
    public string? PhoneCode { get; init; }
}
