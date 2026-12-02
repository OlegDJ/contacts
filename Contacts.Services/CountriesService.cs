using Contacts.ServiceContracts;
using Contacts.Dtos.Countries;

namespace Contacts.Services;

public class CountriesService : ICountriesService
{
    public Task<CountryResponse?> AddCountry(CountryAddRequest? request)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteCountry(Guid? id)
    {
        throw new NotImplementedException();
    }

    public Task<CountryResponse?> EditCountry(CountryEditRequest? request)
    {
        throw new NotImplementedException();
    }

    public Task<List<CountryResponse>?> GetAllCountries()
    {
        throw new NotImplementedException();
    }

    public Task<CountryResponse?> GetCountryById(Guid? id)
    {
        throw new NotImplementedException();
    }
}
