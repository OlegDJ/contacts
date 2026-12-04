using Contacts.Dtos.Countries;
using Contacts.ServiceContracts;
using Contacts.Services;

namespace Contacts.Tests;

public class CountriesServiceTests
{
    private readonly ICountriesService _countriesService;

    public CountriesServiceTests()
    {
        _countriesService = new CountriesService();
    }

    #region GetCountryById
    [Fact]
    public async Task GetCountryById_NullCountries()
    {
        Guid id = Guid.NewGuid();

        CountryResponse? getResponse = await _countriesService.GetCountryById(id);

        Assert.Null(getResponse);
    }

    [Fact]
    public async Task GetCountryById_InvalidId()
    {
        CountryAddRequest request = new() { Name = "USA" };
        await _countriesService.AddCountry(request);

        Guid invalidId = Guid.NewGuid();
        CountryResponse? getResponse = await _countriesService.GetCountryById(invalidId);
        Assert.Null(getResponse);
    }

    [Fact]
    public async Task GetCountryById_ValidId()
    {
        CountryAddRequest request = new() { Name = "USA" };

        CountryResponse? addResponse = await _countriesService.AddCountry(request);
        if (addResponse == null) Assert.Fail();

        CountryResponse? getResponse = await _countriesService.GetCountryById(addResponse.Id);
        Assert.Equal<CountryResponse>(addResponse, getResponse);
    }
    #endregion

    #region GetAllCountries
    [Fact]
    public async Task GetAllCountries_EmptyCountries()
    {
        List<CountryResponse> actualResponse = await _countriesService.GetAllCountries();

        Assert.Empty(actualResponse);
    }

    [Fact]
    public async Task GetAllCountries_ValidCountries_Multiple()
    {
        CountryAddRequest request1 = new() { Name = "USA" };
        CountryResponse? addResponse1 = await _countriesService.AddCountry(request1);
        
        CountryAddRequest request2 = new() { Name = "Poland" };
        CountryResponse? addResponse2 = await _countriesService.AddCountry(request2);

        List<CountryResponse> getResponse = await _countriesService.GetAllCountries();
        Assert.Contains(addResponse1, getResponse);
        Assert.Contains(addResponse2, getResponse);
    }
    #endregion

    #region AddCountry
    [Fact]
    public async Task AddCountry_NullName()
    {
        CountryAddRequest request = new() { Name = null!, PhoneCode = "+1" };
        
        await Assert.ThrowsAsync<ArgumentException>(async () =>
        {
            await _countriesService.AddCountry(request);
        });
    }

    [Fact]
    public async Task AddCountry_DuplicateNames_SameCase()
    {
        CountryAddRequest request = new() { Name = "USA" };

        await _countriesService.AddCountry(request);
        
        CountryResponse? duplicateResponse = await _countriesService.AddCountry(request);
        Assert.Null(duplicateResponse);
    }

    [Fact]
    public async Task AddCountry_DuplicateNames_DifferentCase()
    {
        CountryAddRequest uppercaseRequest = new() { Name = "USA" };
        await _countriesService.AddCountry(uppercaseRequest);

        CountryAddRequest lowercaseRequest = new() { Name = "usa" };
        CountryResponse? lowercaseResponse = await _countriesService.AddCountry(lowercaseRequest);
        Assert.Null(lowercaseResponse);
    }

    [Fact]
    public async Task AddCountry_ValidRequest_Full()
    {
        CountryAddRequest request = new() { Name = "USA", PhoneCode = "+1" };

        CountryResponse? addResponse = await _countriesService.AddCountry(request);
        Assert.NotNull(addResponse);
        Assert.NotEqual(Guid.Empty, addResponse.Id);

        List<CountryResponse> getResponse = await _countriesService.GetAllCountries();
        Assert.Contains(addResponse, getResponse);
    }

    [Fact]
    public async Task AddCountry_ValidRequest_NoPhoneCode()
    {
        CountryAddRequest request = new() { Name = "USA" };

        CountryResponse? addResponse = await _countriesService.AddCountry(request);
        Assert.NotNull(addResponse);
        Assert.NotEqual(Guid.Empty, addResponse.Id);

        List<CountryResponse> getResponse = await _countriesService.GetAllCountries();
        Assert.Contains(addResponse, getResponse);
    }

    [Fact]
    public async Task AddCountry_ValidRequest_Multiple_NoPhoneCode()
    {
        CountryAddRequest request1 = new() { Name = "USA" };
        CountryResponse? addResponse1 = await _countriesService.AddCountry(request1);
        Assert.NotNull(addResponse1);
        Assert.NotEqual(Guid.Empty, addResponse1.Id);

        CountryAddRequest request2 = new() { Name = "Poland" };
        CountryResponse? addResponse2 = await _countriesService.AddCountry(request2);
        Assert.NotNull(addResponse2);
        Assert.NotEqual(Guid.Empty, addResponse2.Id);

        List<CountryResponse> getResponse = await _countriesService.GetAllCountries();
        Assert.Contains(addResponse1, getResponse);
        Assert.Contains(addResponse2, getResponse);
    }
    #endregion
}
