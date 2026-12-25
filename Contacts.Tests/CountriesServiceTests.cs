// This file was written with the assistance of an AI model.

using Contacts.Services;
using Contacts.ServiceContracts;
using Contacts.Entities;
using Contacts.Dtos.Countries;

namespace Contacts.Tests;

public class CountriesServiceTests : SqliteTestsBase
{
#pragma warning disable CA1859
    private readonly ICountriesService _countriesService;
#pragma warning restore CA1859

    public CountriesServiceTests()
    {
        ContactsDbContext db = CreateContext();
        _countriesService = new CountriesService(db);
    }

    #region GetCountryById
    [Fact]
    public async Task GetCountryById_NoCountries_ReturnsNull()
    {
        CountryResponse? response = await _countriesService.GetCountryById(Guid.NewGuid());

        Assert.Null(response);
    }

    [Fact]
    public async Task GetCountryById_UnknownId_ReturnsNull()
    {
        await AddValidCountry("USA");

        CountryResponse? response = await _countriesService.GetCountryById(Guid.NewGuid());

        Assert.Null(response);
    }

    [Fact]
    public async Task GetCountryById_ExistingId_ReturnsMatchingCountry()
    {
        await AddValidCountry("USA", "+1");
        CountryResponse poland = await AddValidCountry("Poland", "+48");

        CountryResponse? response = await _countriesService.GetCountryById(poland.Id);

        Assert.Equal(poland, response);
    }
    #endregion

    #region GetAllCountries
    [Fact]
    public async Task GetAllCountries_NoCountries_ReturnsEmptyList()
    {
        List<CountryResponse> response = await _countriesService.GetAllCountries();

        Assert.Empty(response);
    }

    [Fact]
    public async Task GetAllCountries_MultipleCountries_ReturnsAllOfThem()
    {
        CountryResponse usa = await AddValidCountry("USA", "+1");
        CountryResponse poland = await AddValidCountry("Poland", "+48");

        List<CountryResponse> response = await _countriesService.GetAllCountries();

        Assert.Equal(2, response.Count);
        Assert.Contains(usa, response);
        Assert.Contains(poland, response);
    }

    [Fact]
    public async Task GetAllCountries_ModifyingReturnedList_DoesNotAffectStoredCountries()
    {
        await AddValidCountry("USA");

        List<CountryResponse> firstResponse = await _countriesService.GetAllCountries();
        firstResponse.Clear();

        List<CountryResponse> secondResponse = await _countriesService.GetAllCountries();
        Assert.Single(secondResponse);
    }
    #endregion

    #region AddCountry
    [Fact]
    public async Task AddCountry_ValidRequest_CountryIsSavedToDatabase()
    {
        CountryResponse added = await AddValidCountry("USA", "+1");

        using ContactsDbContext db = CreateContext();
        Country? stored = await db.Country.FindAsync([added.Id], TestContext.Current.CancellationToken);

        Assert.NotNull(stored);
        Assert.Equal("USA", stored.Name);
    }

    [Fact]
    public async Task AddCountry_NullRequest_ThrowsArgumentNullException()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(async () =>
        {
            await _countriesService.AddCountry(null!);
        });
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task AddCountry_MissingName_ThrowsArgumentException(string? name)
    {
        CountryAddRequest request = new() { Name = name! };

        await Assert.ThrowsAsync<ArgumentException>(async () =>
        {
            await _countriesService.AddCountry(request);
        });
    }

    [Fact]
    public async Task AddCountry_NameLongerThanLimit_ThrowsArgumentException()
    {
        CountryAddRequest request = new() { Name = new string('a', 101) };

        await Assert.ThrowsAsync<ArgumentException>(async () =>
        {
            await _countriesService.AddCountry(request);
        });
    }

    [Fact]
    public async Task AddCountry_NameAtLimit_ReturnsAddedCountry()
    {
        string name = new('a', 100);

        CountryResponse response = await AddValidCountry(name);

        Assert.Equal(name, response.Name);
    }

    [Fact]
    public async Task AddCountry_PhoneCodeLongerThanLimit_ThrowsArgumentException()
    {
        CountryAddRequest request = new() { Name = "USA", PhoneCode = "+12345" };

        await Assert.ThrowsAsync<ArgumentException>(async () =>
        {
            await _countriesService.AddCountry(request);
        });
    }

    [Fact]
    public async Task AddCountry_PhoneCodeAtLimit_ReturnsAddedCountry()
    {
        CountryResponse response = await AddValidCountry("USA", "+1234");

        Assert.Equal("+1234", response.PhoneCode);
    }

    [Fact]
    public async Task AddCountry_InvalidRequest_DoesNotStoreCountry()
    {
        CountryAddRequest request = new() { Name = string.Empty };

        await Assert.ThrowsAsync<ArgumentException>(async () =>
        {
            await _countriesService.AddCountry(request);
        });

        List<CountryResponse> countries = await _countriesService.GetAllCountries();
        Assert.Empty(countries);
    }

    [Fact]
    public async Task AddCountry_ValidRequest_ReturnsCountryWithGeneratedId()
    {
        CountryResponse response = await AddValidCountry("USA", "+1");

        Assert.NotEqual(Guid.Empty, response.Id);
        Assert.Equal("USA", response.Name);
        Assert.Equal("+1", response.PhoneCode);
    }

    [Fact]
    public async Task AddCountry_NoPhoneCode_ReturnsCountryWithNullPhoneCode()
    {
        CountryResponse response = await AddValidCountry("USA");

        Assert.Null(response.PhoneCode);
    }

    [Fact]
    public async Task AddCountry_ValidRequest_CountryCanBeRetrievedById()
    {
        CountryResponse added = await AddValidCountry("USA", "+1");

        CountryResponse? retrieved = await _countriesService.GetCountryById(added.Id);

        Assert.Equal(added, retrieved);
    }

    [Fact]
    public async Task AddCountry_DifferentNames_AssignsUniqueIds()
    {
        CountryResponse usa = await AddValidCountry("USA");
        CountryResponse poland = await AddValidCountry("Poland");

        Assert.NotEqual(usa.Id, poland.Id);
    }

    [Fact]
    public async Task AddCountry_SamePhoneCodeDifferentNames_AddsBoth()
    {
        await AddValidCountry("USA", "+1");
        await AddValidCountry("Canada", "+1");

        List<CountryResponse> countries = await _countriesService.GetAllCountries();

        Assert.Equal(2, countries.Count);
    }

    [Theory]
    [InlineData("USA")]
    [InlineData("usa")]
    [InlineData("UsA")]
    public async Task AddCountry_DuplicateName_ReturnsNullAndKeepsOriginal(string duplicateName)
    {
        CountryResponse original = await AddValidCountry("USA", "+1");

        CountryResponse? duplicate = await _countriesService.AddCountry(
            new() { Name = duplicateName, PhoneCode = "+999" }
        );

        Assert.Null(duplicate);
        List<CountryResponse> countries = await _countriesService.GetAllCountries();
        Assert.Single(countries);
        Assert.Equal(original, countries[0]);
    }
    #endregion

    #region EditCountry
    [Fact]
    public async Task EditCountry_NullRequest_ThrowsArgumentNullException()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(async () =>
        {
            await _countriesService.EditCountry(null!);
        });
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public async Task EditCountry_MissingName_ThrowsArgumentException(string? name)
    {
        CountryResponse usa = await AddValidCountry("USA");
        CountryEditRequest request = new() { Id = usa.Id, Name = name! };

        await Assert.ThrowsAsync<ArgumentException>(async () =>
        {
            await _countriesService.EditCountry(request);
        });
    }

    [Fact]
    public async Task EditCountry_NameLongerThanLimit_ThrowsArgumentException()
    {
        CountryResponse usa = await AddValidCountry("USA");
        CountryEditRequest request = new() { Id = usa.Id, Name = new string('a', 101) };

        await Assert.ThrowsAsync<ArgumentException>(async () =>
        {
            await _countriesService.EditCountry(request);
        });
    }

    [Fact]
    public async Task EditCountry_PhoneCodeLongerThanLimit_ThrowsArgumentException()
    {
        CountryResponse usa = await AddValidCountry("USA");
        CountryEditRequest request = new() { Id = usa.Id, Name = "USA", PhoneCode = "+12345" };

        await Assert.ThrowsAsync<ArgumentException>(async () =>
        {
            await _countriesService.EditCountry(request);
        });
    }

    [Fact]
    public async Task EditCountry_InvalidRequest_DoesNotChangeStoredCountry()
    {
        CountryResponse usa = await AddValidCountry("USA", "+1");
        CountryEditRequest request = new() { Id = usa.Id, Name = string.Empty, PhoneCode = "+999" };

        await Assert.ThrowsAsync<ArgumentException>(async () =>
        {
            await _countriesService.EditCountry(request);
        });

        CountryResponse? stored = await _countriesService.GetCountryById(usa.Id);
        Assert.Equal(usa, stored);
    }

    [Fact]
    public async Task EditCountry_UnknownId_ReturnsNull()
    {
        await AddValidCountry("USA");
        CountryEditRequest request = new() { Id = Guid.NewGuid(), Name = "Poland" };

        CountryResponse? response = await _countriesService.EditCountry(request);

        Assert.Null(response);
    }

    [Fact]
    public async Task EditCountry_UnknownId_DoesNotAddCountry()
    {
        await AddValidCountry("USA");
        CountryEditRequest request = new() { Id = Guid.NewGuid(), Name = "Poland" };

        await _countriesService.EditCountry(request);

        List<CountryResponse> countries = await _countriesService.GetAllCountries();
        Assert.Single(countries);
    }

    [Fact]
    public async Task EditCountry_ValidRequest_ReturnsUpdatedCountryWithSameId()
    {
        CountryResponse usa = await AddValidCountry("USA", "+1");
        CountryEditRequest request = new() { Id = usa.Id, Name = "Poland", PhoneCode = "+48" };

        CountryResponse? response = await _countriesService.EditCountry(request);

        Assert.NotNull(response);
        Assert.Equal(usa.Id, response.Id);
        Assert.Equal("Poland", response.Name);
        Assert.Equal("+48", response.PhoneCode);
    }

    [Fact]
    public async Task EditCountry_ValidRequest_ChangesAreVisibleWhenRetrievedById()
    {
        CountryResponse usa = await AddValidCountry("USA", "+1");
        CountryEditRequest request = new() { Id = usa.Id, Name = "Poland", PhoneCode = "+48" };

        CountryResponse? edited = await _countriesService.EditCountry(request);

        CountryResponse? retrieved = await _countriesService.GetCountryById(usa.Id);
        Assert.Equal(edited, retrieved);
    }

    [Fact]
    public async Task EditCountry_ValidRequest_DoesNotChangeCountryCount()
    {
        CountryResponse usa = await AddValidCountry("USA");
        await AddValidCountry("Canada");
        CountryEditRequest request = new() { Id = usa.Id, Name = "Poland" };

        await _countriesService.EditCountry(request);

        List<CountryResponse> countries = await _countriesService.GetAllCountries();
        Assert.Equal(2, countries.Count);
    }

    [Fact]
    public async Task EditCountry_ValidRequest_DoesNotAffectOtherCountries()
    {
        CountryResponse usa = await AddValidCountry("USA", "+1");
        CountryResponse canada = await AddValidCountry("Canada", "+1");
        CountryEditRequest request = new() { Id = usa.Id, Name = "Poland", PhoneCode = "+48" };

        await _countriesService.EditCountry(request);

        CountryResponse? retrieved = await _countriesService.GetCountryById(canada.Id);
        Assert.Equal(canada, retrieved);
    }

    [Fact]
    public async Task EditCountry_NoPhoneCode_ClearsExistingPhoneCode()
    {
        CountryResponse usa = await AddValidCountry("USA", "+1");
        CountryEditRequest request = new() { Id = usa.Id, Name = "USA" };

        CountryResponse? response = await _countriesService.EditCountry(request);

        Assert.NotNull(response);
        Assert.Null(response.PhoneCode);
    }

    [Fact]
    public async Task EditCountry_SameData_ReturnsCountryInsteadOfNull()
    {
        CountryResponse usa = await AddValidCountry("USA", "+1");
        CountryEditRequest request = new() { Id = usa.Id, Name = "USA", PhoneCode = "+1" };

        CountryResponse? response = await _countriesService.EditCountry(request);

        Assert.Equal(usa, response);
    }

    [Fact]
    public async Task EditCountry_OnlyNameCaseChanged_ReturnsUpdatedCountry()
    {
        CountryResponse usa = await AddValidCountry("usa");
        CountryEditRequest request = new() { Id = usa.Id, Name = "USA" };

        CountryResponse? response = await _countriesService.EditCountry(request);

        Assert.NotNull(response);
        Assert.Equal("USA", response.Name);
    }

    [Theory]
    [InlineData("Poland")]
    [InlineData("poland")]
    [InlineData("PoLaNd")]
    public async Task EditCountry_NameTakenByAnotherCountry_ReturnsNullAndKeepsOriginal(string takenName)
    {
        CountryResponse usa = await AddValidCountry("USA", "+1");
        await AddValidCountry("Poland", "+48");
        CountryEditRequest request = new() { Id = usa.Id, Name = takenName, PhoneCode = "+999" };

        CountryResponse? response = await _countriesService.EditCountry(request);

        Assert.Null(response);
        CountryResponse? stored = await _countriesService.GetCountryById(usa.Id);
        Assert.Equal(usa, stored);
    }

    [Fact]
    public async Task EditCountry_DeletedCountryId_ReturnsNull()
    {
        CountryResponse usa = await AddValidCountry("USA");
        await _countriesService.DeleteCountry(usa.Id);

        CountryResponse? response = await _countriesService.EditCountry(
            new() { Id = usa.Id, Name = "Poland" }
        );

        Assert.Null(response);
    }
    #endregion

    #region DeleteCountry
    [Fact]
    public async Task DeleteCountry_NoCountries_ReturnsFalse()
    {
        bool result = await _countriesService.DeleteCountry(Guid.NewGuid());

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteCountry_UnknownId_ReturnsFalse()
    {
        await AddValidCountry("USA");

        bool result = await _countriesService.DeleteCountry(Guid.NewGuid());

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteCountry_UnknownId_DoesNotRemoveAnyCountry()
    {
        await AddValidCountry("USA");

        await _countriesService.DeleteCountry(Guid.NewGuid());

        List<CountryResponse> countries = await _countriesService.GetAllCountries();
        Assert.Single(countries);
    }

    [Fact]
    public async Task DeleteCountry_ExistingId_ReturnsTrue()
    {
        CountryResponse usa = await AddValidCountry("USA");

        bool result = await _countriesService.DeleteCountry(usa.Id);

        Assert.True(result);
    }

    [Fact]
    public async Task DeleteCountry_ExistingId_CountryCannotBeRetrievedById()
    {
        CountryResponse usa = await AddValidCountry("USA");

        await _countriesService.DeleteCountry(usa.Id);

        CountryResponse? retrieved = await _countriesService.GetCountryById(usa.Id);
        Assert.Null(retrieved);
    }

    [Fact]
    public async Task DeleteCountry_ExistingId_DoesNotAffectOtherCountries()
    {
        CountryResponse usa = await AddValidCountry("USA", "+1");
        CountryResponse poland = await AddValidCountry("Poland", "+48");
        CountryResponse canada = await AddValidCountry("Canada", "+1");

        await _countriesService.DeleteCountry(poland.Id);

        List<CountryResponse> countries = await _countriesService.GetAllCountries();
        Assert.Equal(2, countries.Count);
        Assert.Contains(usa, countries);
        Assert.Contains(canada, countries);
    }

    [Fact]
    public async Task DeleteCountry_ThenAddSameName_AddsCountryWithNewId()
    {
        CountryResponse original = await AddValidCountry("USA");
        await _countriesService.DeleteCountry(original.Id);

        CountryResponse readded = await AddValidCountry("USA");

        Assert.NotEqual(original.Id, readded.Id);
    }
    #endregion

    private async Task<CountryResponse> AddValidCountry(string name, string? phoneCode = null)
    {
        CountryAddRequest request = new() { Name = name, PhoneCode = phoneCode };

        CountryResponse? response = await _countriesService.AddCountry(request);
        Assert.NotNull(response);

        return response;
    }
}
