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
    public async Task AddCountry_ProperRequest_Full()
    {
        CountryAddRequest request = new() { Name = "USA", PhoneCode = "+1" };

        CountryResponse? response = await _countriesService.AddCountry(request);

        Assert.True(response?.Id != Guid.Empty);
    }

    [Fact]
    public async Task AddCountry_ProperRequest_NoPhoneCode()
    {
        CountryAddRequest request = new() { Name = "USA" };

        CountryResponse? response = await _countriesService.AddCountry(request);

        Assert.True(response?.Id != Guid.Empty);
    }
    #endregion
}
