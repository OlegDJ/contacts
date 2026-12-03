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

    #region GetAllCountries
    [Fact]
    public async Task GetAllCountries_EmptyCountries()
    {
        List<CountryResponse>? actualResponse = await _countriesService.GetAllCountries();

        Assert.Empty(actualResponse!);
    }

    [Fact]
    public async Task GetAllCountries_ValidCountries()
    {
        CountryAddRequest request1 = new() { Name = "USA" };
        CountryResponse? expectedResponse1 = await _countriesService.AddCountry(request1);
        
        CountryAddRequest request2 = new() { Name = "Poland" };
        CountryResponse? expectedResponse2 = await _countriesService.AddCountry(request2);

        List<CountryResponse>? actualResponse = await _countriesService.GetAllCountries();
        if (actualResponse == null) Assert.Fail();

        Assert.Equal<CountryResponse>(expectedResponse1, actualResponse[0]);
        Assert.Equal<CountryResponse>(expectedResponse2, actualResponse[1]);
    }
    #endregion

    #region AddCountry
    [Fact]
    public async Task AddCountry_NullRequest()
    {
        CountryAddRequest request = null!;

        await Assert.ThrowsAsync<ArgumentNullException>(async () =>
        {
            await _countriesService.AddCountry(request);
        });
    }

    [Fact]
    public async Task AddCountry_NullName()
    {
        CountryAddRequest request = new() { Name = null!, PhoneCode = "+1" };
        
        await Assert.ThrowsAsync<NullReferenceException>(async () =>
        {
            await _countriesService.AddCountry(request);
        });
    }

    [Fact]
    public async Task AddCountry_DuplicateNames()
    {
        CountryAddRequest request1 = new() { Name = "USA", PhoneCode = "+1" };
        await _countriesService.AddCountry(request1);
        
        CountryAddRequest request2 = new() { Name = "USA" };
        await Assert.ThrowsAsync<ArgumentException>(async () =>
        {
            await _countriesService.AddCountry(request2);
        });
    }

    [Fact]
    public async Task AddCountry_ValidRequest_Full()
    {
        CountryAddRequest request = new() { Name = "USA", PhoneCode = "+1" };

        CountryResponse? response1 = await _countriesService.AddCountry(request);
        Assert.True(response1?.Id != Guid.Empty);

        List<CountryResponse>? response2 = await _countriesService.GetAllCountries();
        if (response2 == null) Assert.Fail();
        else Assert.Contains(response1, response2);
    }

    [Fact]
    public async Task AddCountry_ValidRequest_NoPhoneCode()
    {
        CountryAddRequest request = new() { Name = "USA" };

        CountryResponse? response = await _countriesService.AddCountry(request);

        Assert.True(response?.Id != Guid.Empty);
    }
    #endregion
}
