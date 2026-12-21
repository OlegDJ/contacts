using System.ComponentModel.DataAnnotations;

namespace Contacts.Dtos.Countries;

public abstract record CountryRequest
{
    [Required]
    [StringLength(100)]
    public required string Name { get; init; }

    [StringLength(5)]
    public string? PhoneCode { get; init; }
}
