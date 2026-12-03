using Contacts.ServiceContracts;
using Contacts.Dtos.Countries;
using Contacts.Entities;

namespace Contacts.Services;

public class CountriesService : ICountriesService
{
    readonly List<Country> _countries = [];

    public async Task<CountryResponse?> GetCountryById(Guid? id)
    {
        throw new NotImplementedException();
    }

    public async Task<List<CountryResponse>?> GetAllCountries()
    {
        return [.. _countries.Select(c => c.ToCountryResponse())];
    }

    public async Task<CountryResponse?> AddCountry(CountryAddRequest? request)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (request.Name == null) throw new NullReferenceException();

        Country country = request.ToCountry();

        if (_countries.Any(c => c.Name == request.Name))
            throw new ArgumentException($"Country with {request.Name} already exists.");

        country.Id = Guid.NewGuid();

        _countries.Add(country);

        return country.ToCountryResponse();
    }

    public async Task<CountryResponse?> EditCountry(CountryEditRequest? request)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> DeleteCountry(Guid? id)
    {
        throw new NotImplementedException();
    }
}
