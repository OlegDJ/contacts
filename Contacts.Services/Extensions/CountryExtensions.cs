using Contacts.Entities;
using Contacts.Dtos.Countries;

namespace Contacts.Services.Extensions;

public static class CountryExtensions
{
    public static CountryResponse ToCountryResponse(this Country country) =>
        new()
        {
            Id = country.Id,
            Name = country.Name,
            PhoneCode = country.PhoneCode
        };

    public static Country ToCountry(this CountryAddRequest request)
    {
        Country country = MapRequestToCountry(request);
        country.Id = Guid.NewGuid();

        return country;
    }

    public static Country ToCountry(this CountryEditRequest request)
    {
        Country country = MapRequestToCountry(request);
        country.Id = request.Id;
        
        return country;
    }

    private static Country MapRequestToCountry(CountryRequest request) =>
        new()
        {
            Name = request.Name.Trim(),
            PhoneCode = request.PhoneCode
        };
}
