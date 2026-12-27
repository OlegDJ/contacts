using Contacts.Dtos.Countries;

namespace Contacts.ServiceContracts;

public interface ICountriesService
{
    Task<CountryResponse?> GetCountryById(Guid id);

    Task<List<CountryResponse>> GetAllCountries();
    
    /// <returns>Added country in CountryResponse if succeeded; otherwise, null.</returns>
    Task<CountryResponse?> AddCountry(CountryAddRequest request);

    /// <returns>Edited country in CountryResponse if succeeded; otherwise, null.</returns>
    Task<CountryResponse?> EditCountry(CountryEditRequest request);

    /// <returns>True if the country was deleted; false if not found.</returns>
    Task<bool> DeleteCountry(Guid id);

    Task ResetMockData();
}
