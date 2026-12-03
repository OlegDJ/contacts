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

        await Assert.ThrowsAsync<ArgumentException>(async () =>
        {
            await _countriesService.AddCountry(request);
        });
    }

    [Fact]
    public async Task AddCountry_DuplicateNames()
    {
        CountryAddRequest request1 = new() { Name = "USA", PhoneCode = "+1" };

        CountryAddRequest request2 = new() { Name = "USA" };

        await Assert.ThrowsAsync<ArgumentException>(async () =>
        {
            await _countriesService.AddCountry(request1);
            await _countriesService.AddCountry(request2);
        });
    }

    [Fact]
    public async Task AddCountry_ProperRequest()
    {
        CountryAddRequest request = new() { Name = "USA", PhoneCode = "+1" };

        CountryResponse? response = await _countriesService.AddCountry(request);

        Assert.True(response?.Id != Guid.Empty);
    }
}
