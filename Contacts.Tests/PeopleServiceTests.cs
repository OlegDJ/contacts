using Contacts.Dtos.Countries;
using Contacts.Dtos.Enums;
using Contacts.Dtos.People;
using Contacts.ServiceContracts;
using Contacts.Services;

namespace Contacts.Tests;

public class PeopleServiceTests
{
    private readonly ICountriesService _countriesService;

    private readonly IPeopleService _peopleService;

    public PeopleServiceTests()
    {
        _countriesService = new CountriesService();
        _peopleService = new PeopleService(_countriesService);
    }

    public static TheoryData<PersonAddRequest> InvalidRequests =>
    [
        new PersonAddRequest { Name = null! },
        new PersonAddRequest { Name = "" },
        new PersonAddRequest { Name = "   " },
        new PersonAddRequest { Name = new string('a', 101) },
        new PersonAddRequest { Name = "John", Surname = new string('a', 101) },
        new PersonAddRequest { Name = "John", Gender = (Gender)99 },
        new PersonAddRequest { Name = "John", BirthDate = DateOnly.FromDateTime(DateTime.Today).AddDays(1) },
        new PersonAddRequest { Name = "John", EmailAddress = "john.example.com" },
        new PersonAddRequest { Name = "John", EmailAddress = new string('a', 243) + "@example.com" },
        new PersonAddRequest { Name = "John", PhoneNumber = "not a phone" },
        new PersonAddRequest { Name = "John", PhoneNumber = new string('1', 21) },
        new PersonAddRequest { Name = "John", HomeAddress = new string('a', 201) },
        new PersonAddRequest { Name = "John", Note = new string('a', 501) }
    ];

    #region GetPersonById
    [Fact]
    public async Task GetPersonById_NoPeople_ReturnsNull()
    {
        PersonResponse? response = await _peopleService.GetPersonById(Guid.NewGuid());

        Assert.Null(response);
    }

    [Fact]
    public async Task GetPersonById_UnknownId_ReturnsNull()
    {
        await AddValidPerson("John");

        PersonResponse? response = await _peopleService.GetPersonById(Guid.NewGuid());

        Assert.Null(response);
    }

    [Fact]
    public async Task GetPersonById_ExistingId_ReturnsMatchingPerson()
    {
        await AddValidPerson("John");
        PersonResponse anna = await AddValidPerson("Anna");

        PersonResponse? response = await _peopleService.GetPersonById(anna.Id);

        Assert.Equal(anna, response);
    }
    #endregion

    #region GetAllPeople
    [Fact]
    public async Task GetAllPeople_NoPeople_ReturnsEmptyList()
    {
        List<PersonResponse> response = await _peopleService.GetAllPeople();

        Assert.Empty(response);
    }

    [Fact]
    public async Task GetAllPeople_MultiplePeople_ReturnsAllOfThem()
    {
        PersonResponse john = await AddValidPerson("John");
        PersonResponse anna = await AddValidPerson("Anna");

        List<PersonResponse> response = await _peopleService.GetAllPeople();

        Assert.Equal(2, response.Count);
        Assert.Contains(john, response);
        Assert.Contains(anna, response);
    }

    [Fact]
    public async Task GetAllPeople_ModifyingReturnedList_DoesNotAffectStoredPeople()
    {
        await AddValidPerson("John");

        List<PersonResponse> firstResponse = await _peopleService.GetAllPeople();
        firstResponse.Clear();

        List<PersonResponse> secondResponse = await _peopleService.GetAllPeople();
        Assert.Single(secondResponse);
    }
    #endregion

    #region AddPerson
    [Fact]
    public async Task AddPerson_NullRequest_ThrowsArgumentNullException()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(async () =>
        {
            await _peopleService.AddPerson(null!);
        });
    }

    [Theory]
    [MemberData(nameof(InvalidRequests))]
    public async Task AddPerson_InvalidRequest_ThrowsArgumentExceptionAndDoesNotStorePerson(PersonAddRequest request)
    {
        await Assert.ThrowsAsync<ArgumentException>(async () =>
        {
            await _peopleService.AddPerson(request);
        });

        List<PersonResponse> people = await _peopleService.GetAllPeople();
        Assert.Empty(people);
    }

    [Fact]
    public async Task AddPerson_FieldsAtLimit_ReturnsAddedPerson()
    {
        PersonAddRequest request = new()
        {
            Name = new string('a', 100),
            Surname = new string('a', 100),
            BirthDate = DateOnly.FromDateTime(DateTime.Today),
            EmailAddress = new string('a', 242) + "@example.com",
            PhoneNumber = new string('1', 20),
            HomeAddress = new string('a', 200),
            Note = new string('a', 500)
        };

        PersonResponse? response = await _peopleService.AddPerson(request);

        Assert.NotNull(response);
        Assert.Equal(ToExpectedResponse(response.Id, request), response);
    }

    [Fact]
    public async Task AddPerson_AllFields_ReturnsPersonWithGeneratedId()
    {
        CountryResponse poland = await AddValidCountry("Poland");
        PersonAddRequest request = CreateFullRequest(poland.Id);

        PersonResponse? response = await _peopleService.AddPerson(request);

        Assert.NotNull(response);
        Assert.NotEqual(Guid.Empty, response.Id);
        Assert.Equal(ToExpectedResponse(response.Id, request), response);
    }

    [Fact]
    public async Task AddPerson_OnlyName_ReturnsPersonWithNullOptionalFields()
    {
        PersonResponse response = await AddValidPerson("John");

        Assert.Equal(ToExpectedResponse(response.Id, new PersonAddRequest { Name = "John" }), response);
    }

    [Theory]
    [InlineData(Gender.Male)]
    [InlineData(Gender.Female)]
    [InlineData(Gender.NonBinary)]
    [InlineData(Gender.Other)]
    public async Task AddPerson_DefinedGender_ReturnsSameGender(Gender gender)
    {
        PersonResponse? response = await _peopleService.AddPerson(
            new() { Name = "John", Gender = gender }
        );

        Assert.NotNull(response);
        Assert.Equal(gender, response.Gender);
    }

    [Fact]
    public async Task AddPerson_ValidRequest_PersonCanBeRetrievedById()
    {
        PersonResponse added = await AddValidPerson("John");

        PersonResponse? retrieved = await _peopleService.GetPersonById(added.Id);

        Assert.Equal(added, retrieved);
    }

    [Fact]
    public async Task AddPerson_SameData_AddsBothWithUniqueIds()
    {
        PersonResponse first = await AddValidPerson("John");
        PersonResponse second = await AddValidPerson("John");

        Assert.NotEqual(first.Id, second.Id);
        List<PersonResponse> people = await _peopleService.GetAllPeople();
        Assert.Equal(2, people.Count);
    }

    [Fact]
    public async Task AddPerson_UnknownCountryId_ReturnsNullAndDoesNotStorePerson()
    {
        PersonResponse? response = await _peopleService.AddPerson(
            new() { Name = "John", CountryId = Guid.NewGuid() }
        );

        Assert.Null(response);
        List<PersonResponse> people = await _peopleService.GetAllPeople();
        Assert.Empty(people);
    }

    [Fact]
    public async Task AddPerson_DeletedCountryId_ReturnsNull()
    {
        CountryResponse poland = await AddValidCountry("Poland");
        await _countriesService.DeleteCountry(poland.Id);

        PersonResponse? response = await _peopleService.AddPerson(
            new() { Name = "John", CountryId = poland.Id }
        );

        Assert.Null(response);
    }
    #endregion

    #region EditPerson
    [Fact]
    public async Task EditPerson_NullRequest_ThrowsArgumentNullException()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(async () =>
        {
            await _peopleService.EditPerson(null!);
        });
    }

    [Theory]
    [MemberData(nameof(InvalidRequests))]
    public async Task EditPerson_InvalidRequest_ThrowsArgumentExceptionAndKeepsOriginal(PersonAddRequest invalid)
    {
        PersonResponse john = await AddValidPerson("John");
        PersonEditRequest request = ToEditRequest(john.Id, invalid);

        await Assert.ThrowsAsync<ArgumentException>(async () =>
        {
            await _peopleService.EditPerson(request);
        });

        PersonResponse? stored = await _peopleService.GetPersonById(john.Id);
        Assert.Equal(john, stored);
    }

    [Fact]
    public async Task EditPerson_UnknownId_ReturnsNullAndDoesNotAddPerson()
    {
        await AddValidPerson("John");

        PersonResponse? response = await _peopleService.EditPerson(
            new() { Id = Guid.NewGuid(), Name = "Anna" }
        );

        Assert.Null(response);
        List<PersonResponse> people = await _peopleService.GetAllPeople();
        Assert.Single(people);
    }

    [Fact]
    public async Task EditPerson_UnknownCountryId_ReturnsNullAndKeepsOriginal()
    {
        PersonResponse john = await AddValidPerson("John");

        PersonResponse? response = await _peopleService.EditPerson(
            new() { Id = john.Id, Name = "Anna", CountryId = Guid.NewGuid() }
        );

        Assert.Null(response);
        PersonResponse? stored = await _peopleService.GetPersonById(john.Id);
        Assert.Equal(john, stored);
    }

    [Fact]
    public async Task EditPerson_ValidRequest_UpdatesAllFields()
    {
        PersonResponse john = await AddValidPerson("John");
        CountryResponse poland = await AddValidCountry("Poland");
        PersonEditRequest request = ToEditRequest(john.Id, CreateFullRequest(poland.Id));

        PersonResponse? response = await _peopleService.EditPerson(request);

        Assert.Equal(ToExpectedResponse(john.Id, request), response);
        PersonResponse? retrieved = await _peopleService.GetPersonById(john.Id);
        Assert.Equal(response, retrieved);
    }

    [Fact]
    public async Task EditPerson_NoOptionalFields_ClearsExistingValues()
    {
        CountryResponse poland = await AddValidCountry("Poland");
        PersonResponse? anna = await _peopleService.AddPerson(CreateFullRequest(poland.Id));
        Assert.NotNull(anna);
        PersonEditRequest request = new() { Id = anna.Id, Name = "Anna" };

        PersonResponse? response = await _peopleService.EditPerson(request);

        Assert.Equal(ToExpectedResponse(anna.Id, request), response);
    }

    [Fact]
    public async Task EditPerson_ValidRequest_DoesNotAffectOtherPeople()
    {
        PersonResponse john = await AddValidPerson("John");
        PersonResponse anna = await AddValidPerson("Anna");

        await _peopleService.EditPerson(new() { Id = john.Id, Name = "Peter" });

        PersonResponse? retrieved = await _peopleService.GetPersonById(anna.Id);
        Assert.Equal(anna, retrieved);
    }

    [Fact]
    public async Task EditPerson_DeletedPersonId_ReturnsNull()
    {
        PersonResponse john = await AddValidPerson("John");
        await _peopleService.DeletePerson(john.Id);

        PersonResponse? response = await _peopleService.EditPerson(
            new() { Id = john.Id, Name = "Anna" }
        );

        Assert.Null(response);
    }
    #endregion

    #region DeletePerson
    [Fact]
    public async Task DeletePerson_NoPeople_ReturnsFalse()
    {
        bool result = await _peopleService.DeletePerson(Guid.NewGuid());

        Assert.False(result);
    }

    [Fact]
    public async Task DeletePerson_UnknownId_ReturnsFalseAndKeepsPeople()
    {
        await AddValidPerson("John");

        bool result = await _peopleService.DeletePerson(Guid.NewGuid());

        Assert.False(result);
        List<PersonResponse> people = await _peopleService.GetAllPeople();
        Assert.Single(people);
    }

    [Fact]
    public async Task DeletePerson_ExistingId_RemovesOnlyThatPerson()
    {
        PersonResponse john = await AddValidPerson("John");
        PersonResponse anna = await AddValidPerson("Anna");

        bool result = await _peopleService.DeletePerson(john.Id);

        Assert.True(result);
        List<PersonResponse> people = await _peopleService.GetAllPeople();
        Assert.Equal(anna, Assert.Single(people));
    }
    #endregion

    private async Task<PersonResponse> AddValidPerson(string name)
    {
        PersonAddRequest request = new() { Name = name };

        PersonResponse? response = await _peopleService.AddPerson(request);
        Assert.NotNull(response);

        return response;
    }

    private async Task<CountryResponse> AddValidCountry(string name)
    {
        CountryAddRequest request = new() { Name = name };

        CountryResponse? response = await _countriesService.AddCountry(request);
        Assert.NotNull(response);

        return response;
    }

    private static PersonAddRequest CreateFullRequest(Guid countryId)
    {
        return new()
        {
            Name = "Anna",
            Surname = "Kowalska",
            Gender = Gender.Female,
            BirthDate = new DateOnly(1990, 5, 20),
            EmailAddress = "anna@example.com",
            PhoneNumber = "+48 123 456 789",
            HomeAddress = "1 Main Street",
            CountryId = countryId,
            Note = "Friend"
        };
    }

    private static PersonEditRequest ToEditRequest(Guid id, PersonRequest request)
    {
        return new()
        {
            Id = id,
            Name = request.Name,
            Surname = request.Surname,
            Gender = request.Gender,
            BirthDate = request.BirthDate,
            EmailAddress = request.EmailAddress,
            PhoneNumber = request.PhoneNumber,
            HomeAddress = request.HomeAddress,
            CountryId = request.CountryId,
            Note = request.Note
        };
    }

    private static PersonResponse ToExpectedResponse(Guid id, PersonRequest request)
    {
        return new(
            id,
            request.Name,
            request.Surname,
            request.Gender,
            request.BirthDate,
            request.EmailAddress,
            request.PhoneNumber,
            request.HomeAddress,
            request.CountryId,
            request.Note
        );
    }
}