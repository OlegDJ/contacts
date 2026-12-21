namespace Contacts.Dtos.Countries;

public record CountryEditRequest : CountryRequest
{
    public required Guid Id { get; init; }
}
