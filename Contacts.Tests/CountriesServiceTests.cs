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
}
