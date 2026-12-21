using Contacts.Services.Extensions;
using Contacts.Services.Parsing;
using Contacts.ServiceContracts;
using Contacts.Entities;
using Contacts.Dtos.Countries;
using Contacts.Dtos.Validation;

namespace Contacts.Services;

public class CountriesService(bool loadMockData = true) : ICountriesService
{
    private const string MOCK_DATA_FILE_PATH = "./MockData/countries.json";

    private readonly List<Country> _countries = loadMockData ?
        JsonParser.FileToList<Country>(MOCK_DATA_FILE_PATH) : [];

    public async Task<CountryResponse?> GetCountryById(Guid id) =>
        _countries.FirstOrDefault(c => c.Id == id)?.ToCountryResponse();

    public async Task<List<CountryResponse>> GetAllCountries() =>
        [.. _countries.Select(c => c.ToCountryResponse())];

    public async Task<CountryResponse?> AddCountry(CountryAddRequest request)
    {
        ValidationHelper.ValidateModel(request);

        if (_countries.Any(c =>
            c.Name.Trim().Equals(request.Name.Trim(), StringComparison.OrdinalIgnoreCase)
        ))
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
            c.Name.Trim().Equals(request.Name.Trim(), StringComparison.OrdinalIgnoreCase)
        ))
            return null;

        Country? country = _countries.FirstOrDefault(c => c.Id == request.Id);
        if (country == null) return null;

        country.Name = request.Name;
        country.PhoneCode = request.PhoneCode;

        return country.ToCountryResponse();
    }

    public async Task<bool> DeleteCountry(Guid id) =>
        _countries.RemoveAll(c => c.Id == id) > 0;
}
