using Contacts.Dtos.Countries;

namespace Contacts.ServiceContracts;

public interface ICountriesService
{
    Task<CountryResponse?> GetCountryById(Guid? id);

    Task<List<CountryResponse>?> GetAllCountries();

    Task<CountryResponse?> AddCountry(CountryAddRequest? request);

    Task<CountryResponse?> EditCountry(CountryEditRequest? request);

    Task<bool> DeleteCountry(Guid? id);
}
