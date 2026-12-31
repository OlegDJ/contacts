using Contacts.Dtos.Countries;

namespace Contacts.ServiceContracts;

public interface ICountriesService
{
    Task<CountryResponse?> GetCountryById(Guid id);

    /// <returns>List of all existing country entries in CountryResponse.</returns>
    Task<List<CountryResponse>> GetCountries();
    
    /// <returns>Added country in CountryResponse if succeeded; otherwise, null.</returns>
    Task<CountryResponse?> AddCountry(CountryAddRequest request);

    /// <returns>Edited country in CountryResponse if succeeded; otherwise, null.</returns>
    Task<CountryResponse?> EditCountry(CountryEditRequest request);

    /// <returns>True if the country was deleted; false if not found.</returns>
    Task<bool> DeleteCountry(Guid id);

    Task ResetMockData();
}
