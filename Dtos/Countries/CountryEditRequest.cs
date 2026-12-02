namespace Contacts.Dtos.Countries;

public record CountryEditRequest : CountryRequest
{
    public Guid Id { get; init; }
}
