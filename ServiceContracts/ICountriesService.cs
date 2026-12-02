using Contacts.Dtos.Countries;

namespace Contacts.ServiceContracts;

public interface ICountriesService
{
    Task<CountryResponse?> GetCountryById(Guid? id);

    Task<List<CountryResponse>?> GetAllCountries();

    Task<CountryResponse?> AddCountry(CountryAddRequest? request);

    Task<CountryResponse?> EditCountry(CountryEditRequest? request);

    /// <returns>True if the country was deleted; false if not found.</returns>
    Task<bool> DeleteCountry(Guid? id);
}
