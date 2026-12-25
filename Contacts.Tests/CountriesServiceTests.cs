// This file was written with the assistance of an AI model.

using AutoFixture;
using FluentAssertions;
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

    public static TheoryData<CountryAddRequest> InvalidRequests =>
    [
        new CountryAddRequest { Name = null! },
        new CountryAddRequest { Name = "" },
        new CountryAddRequest { Name = "   " },
        new CountryAddRequest { Name = new string('a', 101) },
        new CountryAddRequest { Name = "USA", PhoneCode = "+12345" },
        new CountryAddRequest { Name = "USA", PhoneCode = "48" },
        new CountryAddRequest { Name = "USA", PhoneCode = "+0" },
        new CountryAddRequest { Name = "USA", PhoneCode = "+4a" }
    ];

    #region GetCountryById
    [Fact]
    public async Task GetCountryById_UnknownId_ReturnsNull()
    {
        await AddValidCountry();

        CountryResponse? response = await _countriesService.GetCountryById(Guid.NewGuid());

        response.Should().BeNull();
    }

    [Fact]
    public async Task GetCountryById_ExistingId_ReturnsMatchingCountry()
    {
        await AddValidCountry();
        CountryResponse country = await AddValidCountry();

        CountryResponse? response = await _countriesService.GetCountryById(country.Id);

        response.Should().Be(country);
    }
    #endregion

    #region GetAllCountries
    [Fact]
    public async Task GetAllCountries_NoCountries_ReturnsEmptyList()
    {
        List<CountryResponse> response = await _countriesService.GetAllCountries();

        response.Should().BeEmpty();
    }

    [Fact]
    public async Task GetAllCountries_MultipleCountries_ReturnsAllOfThem()
    {
        CountryResponse first = await AddValidCountry();
        CountryResponse second = await AddValidCountry();

        List<CountryResponse> response = await _countriesService.GetAllCountries();

        response.Should().BeEquivalentTo([first, second]);
    }
    #endregion

    #region AddCountry
    [Fact]
    public async Task AddCountry_NullRequest_ThrowsArgumentNullException()
    {
        Func<Task> act = () => _countriesService.AddCountry(null!);

        await act.Should().ThrowExactlyAsync<ArgumentNullException>();
    }

    [Theory]
    [MemberData(nameof(InvalidRequests))]
    public async Task AddCountry_InvalidRequest_ThrowsArgumentExceptionAndDoesNotStoreCountry(
        CountryAddRequest request
    )
    {
        Func<Task> act = () => _countriesService.AddCountry(request);

        await act.Should().ThrowExactlyAsync<ArgumentException>();
        (await _countriesService.GetAllCountries()).Should().BeEmpty();
    }

    [Fact]
    public async Task AddCountry_ValidRequest_ReturnsAndStoresCountry()
    {
        CountryAddRequest request = Fixture.Create<CountryAddRequest>();

        CountryResponse? response = await _countriesService.AddCountry(request);

        response.Should().BeEquivalentTo(request);
        response!.Id.Should().NotBeEmpty();
        (await FindStored<Country>(response.Id)).Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task AddCountry_FieldsAtLimit_ReturnsAddedCountry()
    {
        CountryAddRequest request = new() { Name = new string('a', 100), PhoneCode = "+1234" };

        CountryResponse? response = await _countriesService.AddCountry(request);

        response.Should().BeEquivalentTo(request);
    }

    [Fact]
    public async Task AddCountry_NoPhoneCode_ReturnsCountryWithNullPhoneCode()
    {
        CountryResponse response = await AddValidCountry("USA");

        response.PhoneCode.Should().BeNull();
    }

    [Fact]
    public async Task AddCountry_PaddedName_ReturnsTrimmedName()
    {
        CountryResponse response = await AddValidCountry("  USA  ");

        response.Name.Should().Be("USA");
    }

    [Fact]
    public async Task AddCountry_SamePhoneCodeDifferentNames_AddsBoth()
    {
        await AddValidCountry("USA", "+1");
        await AddValidCountry("Canada", "+1");

        (await _countriesService.GetAllCountries()).Should().HaveCount(2);
    }

    [Theory]
    [InlineData("USA")]
    [InlineData("usa")]
    [InlineData("  UsA  ")]
    public async Task AddCountry_DuplicateName_ReturnsNullAndKeepsOriginal(string duplicateName)
    {
        CountryResponse original = await AddValidCountry("USA");

        CountryResponse? response = await _countriesService.AddCountry(new() { Name = duplicateName });

        response.Should().BeNull();
        (await _countriesService.GetAllCountries()).Should().Equal(original);
    }
    #endregion

    #region EditCountry
    [Fact]
    public async Task EditCountry_NullRequest_ThrowsArgumentNullException()
    {
        Func<Task> act = () => _countriesService.EditCountry(null!);

        await act.Should().ThrowExactlyAsync<ArgumentNullException>();
    }

    [Theory]
    [MemberData(nameof(InvalidRequests))]
    public async Task EditCountry_InvalidRequest_ThrowsArgumentExceptionAndKeepsOriginal(
        CountryAddRequest invalid
    )
    {
        CountryResponse country = await AddValidCountry();
        CountryEditRequest request = new()
        {
            Id = country.Id,
            Name = invalid.Name,
            PhoneCode = invalid.PhoneCode
        };

        Func<Task> act = () => _countriesService.EditCountry(request);

        await act.Should().ThrowExactlyAsync<ArgumentException>();
        (await _countriesService.GetCountryById(country.Id)).Should().Be(country);
    }

    [Fact]
    public async Task EditCountry_UnknownId_ReturnsNullAndDoesNotAddCountry()
    {
        CountryResponse country = await AddValidCountry();

        CountryResponse? response = await _countriesService.EditCountry(
            new() { Id = Guid.NewGuid(), Name = "Poland" }
        );

        response.Should().BeNull();
        (await _countriesService.GetAllCountries()).Should().Equal(country);
    }

    [Fact]
    public async Task EditCountry_ValidRequest_UpdatesOnlyThatCountry()
    {
        CountryResponse usa = await AddValidCountry("USA", "+1");
        CountryResponse canada = await AddValidCountry("Canada", "+1");
        CountryEditRequest request = new() { Id = usa.Id, Name = "Poland", PhoneCode = "+48" };

        CountryResponse? response = await _countriesService.EditCountry(request);

        response.Should().BeEquivalentTo(request);
        (await _countriesService.GetAllCountries()).Should().BeEquivalentTo([response!, canada]);
    }

    [Fact]
    public async Task EditCountry_NoPhoneCode_ClearsExistingPhoneCode()
    {
        CountryResponse usa = await AddValidCountry("USA", "+1");

        CountryResponse? response = await _countriesService.EditCountry(new() { Id = usa.Id, Name = "USA" });

        response.Should().NotBeNull();
        response!.PhoneCode.Should().BeNull();
    }

    [Fact]
    public async Task EditCountry_SameData_ReturnsCountry()
    {
        CountryResponse usa = await AddValidCountry("USA", "+1");

        CountryResponse? response = await _countriesService.EditCountry(
            new() { Id = usa.Id, Name = "USA", PhoneCode = "+1" }
        );

        response.Should().Be(usa);
    }

    [Fact]
    public async Task EditCountry_OnlyNameCaseChanged_ReturnsUpdatedCountry()
    {
        CountryResponse usa = await AddValidCountry("usa");

        CountryResponse? response = await _countriesService.EditCountry(new() { Id = usa.Id, Name = "USA" });

        response.Should().NotBeNull();
        response!.Name.Should().Be("USA");
    }

    [Theory]
    [InlineData("Poland")]
    [InlineData("poland")]
    [InlineData("  PoLaNd  ")]
    public async Task EditCountry_NameTakenByAnotherCountry_ReturnsNullAndKeepsOriginal(string takenName)
    {
        CountryResponse usa = await AddValidCountry("USA");
        await AddValidCountry("Poland");

        CountryResponse? response = await _countriesService.EditCountry(new() { Id = usa.Id, Name = takenName });

        response.Should().BeNull();
        (await _countriesService.GetCountryById(usa.Id)).Should().Be(usa);
    }

    [Fact]
    public async Task EditCountry_DeletedCountryId_ReturnsNull()
    {
        CountryResponse usa = await AddValidCountry("USA");
        await _countriesService.DeleteCountry(usa.Id);

        CountryResponse? response = await _countriesService.EditCountry(new() { Id = usa.Id, Name = "Poland" });

        response.Should().BeNull();
    }
    #endregion

    #region DeleteCountry
    [Fact]
    public async Task DeleteCountry_UnknownId_ReturnsFalseAndKeepsCountries()
    {
        CountryResponse country = await AddValidCountry();

        bool result = await _countriesService.DeleteCountry(Guid.NewGuid());

        result.Should().BeFalse();
        (await _countriesService.GetAllCountries()).Should().Equal(country);
    }

    [Fact]
    public async Task DeleteCountry_ExistingId_RemovesOnlyThatCountry()
    {
        CountryResponse deleted = await AddValidCountry();
        CountryResponse kept = await AddValidCountry();

        bool result = await _countriesService.DeleteCountry(deleted.Id);

        result.Should().BeTrue();
        (await _countriesService.GetAllCountries()).Should().Equal(kept);
    }

    [Fact]
    public async Task DeleteCountry_ThenAddSameName_AddsCountryWithNewId()
    {
        CountryResponse original = await AddValidCountry("USA");
        await _countriesService.DeleteCountry(original.Id);

        CountryResponse readded = await AddValidCountry("USA");

        readded.Id.Should().NotBe(original.Id);
    }
    #endregion

    private Task<CountryResponse> AddValidCountry() =>
        AddValidCountry(Fixture.Create<CountryAddRequest>());

    private Task<CountryResponse> AddValidCountry(string name, string? phoneCode = null) =>
        AddValidCountry(new CountryAddRequest { Name = name, PhoneCode = phoneCode });

    private async Task<CountryResponse> AddValidCountry(CountryAddRequest request)
    {
        CountryResponse? response = await _countriesService.AddCountry(request);
        response.Should().NotBeNull();

        return response!;
    }
}
