using Contacts.Entities;

namespace Contacts.Dtos.Countries;

public static class CountryExtensions
{
    public static CountryResponse ToCountryResponse(this Country country)
    {
        return new(country.Id, country.Name, country.PhoneCode);
    }

    public static Country ToCountry(this CountryAddRequest request)
    {
        return MapRequestToCountry(request);
    }

    public static Country ToCountry(this CountryEditRequest request)
    {
        return MapRequestToCountry(request);
    }

    private static Country MapRequestToCountry(CountryRequest request)
    {
        return new()
        {
            Name = request.Name,
            PhoneCode = request.PhoneCode
        };
    }
}
