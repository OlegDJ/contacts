namespace Contacts.Dtos.Countries;

public record CountryResponse
{
    public required Guid Id { get; init; }
    
    public required string Name { get; init; }

    public string? PhoneCode { get; init; }
}
