using Contacts.ServiceContracts;
using Contacts.Dtos.Countries;
using Contacts.Entities;
using Contacts.Dtos.Validation;

namespace Contacts.Services;

public class CountriesService : ICountriesService
{
    readonly List<Country> _countries = [];

    public async Task<CountryResponse?> GetCountryById(Guid id) =>
        _countries.FirstOrDefault(c => c.Id == id)?.ToCountryResponse();

    public async Task<List<CountryResponse>> GetAllCountries() =>
        [.. _countries.Select(c => c.ToCountryResponse())];

    public async Task<CountryResponse?> AddCountry(CountryAddRequest request)
    {
        ValidationHelper.ValidateModel(request);

        if (_countries.Any(c => c.Name.Equals(request.Name, StringComparison.OrdinalIgnoreCase)))
            return null;

        Country country = request.ToCountry();
        country.Id = Guid.NewGuid();

        _countries.Add(country);

        return country.ToCountryResponse();
    }

    public async Task<CountryResponse?> EditCountry(CountryEditRequest request)
    {
        ValidationHelper.ValidateModel(request);

        if (_countries.Any(c =>
            c.Id != request.Id &&
            c.Name.Equals(request.Name, StringComparison.OrdinalIgnoreCase)
        ))
            return null;

        Country? country = _countries.FirstOrDefault(c => c.Id == request.Id);
        if (country == null) return null;

        country.Name = request.Name;
        country.PhoneCode = request.PhoneCode;

        return country.ToCountryResponse();
    }

    public async Task<bool> DeleteCountry(Guid id)
    {
        throw new NotImplementedException();
    }
}
