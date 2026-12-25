// This file was written with the assistance of an AI model.

using Contacts.Services;
using Contacts.ServiceContracts;
using Contacts.Entities;
using Contacts.Dtos.People;
using Contacts.Dtos.Countries;
using Contacts.Dtos.Enums;

namespace Contacts.Tests;

public class PeopleServiceTests : SqliteTestsBase
{
#pragma warning disable CA1859
    private readonly ICountriesService _countriesService;

    private readonly IPeopleService _peopleService;
#pragma warning restore CA1859

    public PeopleServiceTests()
    {
        ContactsDbContext db = CreateContext();
        
        _countriesService = new CountriesService(db);
        
        _peopleService = new PeopleService(db, _countriesService);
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

    public static TheoryData<PersonField, string[]> AscendingOrders => new()
    {
        { PersonField.Name, ["Anna", "Bob", "Carl"] },
        { PersonField.Surname, ["Bob", "Carl", "Anna"] },
        { PersonField.Gender, ["Carl", "Anna", "Bob"] },
        { PersonField.BirthDate, ["Carl", "Anna", "Bob"] },
        { PersonField.EmailAddress, ["Bob", "Carl", "Anna"] },
        { PersonField.PhoneNumber, ["Carl", "Anna", "Bob"] },
        { PersonField.HomeAddress, ["Carl", "Anna", "Bob"] },
        { PersonField.Country, ["Bob", "Carl", "Anna"] },
        { PersonField.Note, ["Bob", "Carl", "Anna"] }
    };


    #region Database
    [Fact]
    public async Task EditPerson_ValidRequest_ChangesAreSavedToDatabase()
    {
        PersonResponse john = await AddValidPerson("John");

        await _peopleService.EditPerson(new() { Id = john.Id, Name = "Peter" });

        using ContactsDbContext db = CreateContext();
        Person? stored = await db.Person.FindAsync([john.Id], TestContext.Current.CancellationToken);

        Assert.NotNull(stored);
        Assert.Equal("Peter", stored.Name);
    }

    [Fact]
    public async Task DeleteCountry_AssignedToPerson_ClearsPersonCountryId()
    {
        CountryResponse poland = await AddValidCountry("Poland");
        PersonResponse anna = await AddValidPerson(CreateFullRequest(poland.Id));

        await _countriesService.DeleteCountry(poland.Id);

        using ContactsDbContext db = CreateContext();
        Person? stored = await db.Person.FindAsync([anna.Id], TestContext.Current.CancellationToken);

        Assert.NotNull(stored);
        Assert.Null(stored.CountryId);
    }
    #endregion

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

    #region GetFilteredPeople
    [Theory]
    [InlineData(PersonField.Name, "nn")]
    [InlineData(PersonField.Surname, "WALSK")]
    [InlineData(PersonField.Gender, "fem")]
    [InlineData(PersonField.BirthDate, "1990-05")]
    [InlineData(PersonField.EmailAddress, "ANNA@")]
    [InlineData(PersonField.PhoneNumber, "123 456")]
    [InlineData(PersonField.HomeAddress, "main")]
    [InlineData(PersonField.Country, "pol")]
    [InlineData(PersonField.Note, "rien")]
    public async Task GetFilteredPeople_PartialTerm_ReturnsOnlyMatchingPerson(PersonField field, string term)
    {
        (PersonResponse anna, _) = await AddAnnaAndJohn();

        List<PersonResponse> response = await _peopleService.GetFilteredPeople(field, term);

        Assert.Equal(anna, Assert.Single(response));
    }

    [Fact]
    public async Task GetFilteredPeople_MultipleMatches_ReturnsAllOfThem()
    {
        (PersonResponse anna, PersonResponse john) = await AddAnnaAndJohn();

        List<PersonResponse> response = await _peopleService.GetFilteredPeople(PersonField.Name, "n");
        
        Assert.Equal(2, response.Count);
        Assert.Contains(anna, response);
        Assert.Contains(john, response);
    }

    [Fact]
    public async Task GetFilteredPeople_GenderTerm_MatchesOnlyFromStart()
    {
        (_, PersonResponse john) = await AddAnnaAndJohn();

        List<PersonResponse> response = await _peopleService.GetFilteredPeople(PersonField.Gender, "male");

        Assert.Equal(john, Assert.Single(response));
    }

    [Theory]
    [InlineData(PersonField.Name, "Peter")]
    [InlineData(PersonField.Gender, "ale")]
    [InlineData(PersonField.BirthDate, "20.05.1990")]
    [InlineData((PersonField)99, "Anna")]
    public async Task GetFilteredPeople_NoMatch_ReturnsEmptyList(PersonField field, string term)
    {
        await AddAnnaAndJohn();

        List<PersonResponse> response = await _peopleService.GetFilteredPeople(field, term);

        Assert.Empty(response);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public async Task GetFilteredPeople_MissingTerm_ReturnsEmptyList(string? term)
    {
        await AddValidPerson("John");

        List<PersonResponse> response = await _peopleService.GetFilteredPeople(PersonField.Name, term!);

        Assert.Empty(response);
    }

    [Theory]
    [InlineData(PersonField.Surname)]
    [InlineData(PersonField.Gender)]
    [InlineData(PersonField.BirthDate)]
    [InlineData(PersonField.EmailAddress)]
    [InlineData(PersonField.PhoneNumber)]
    [InlineData(PersonField.HomeAddress)]
    [InlineData(PersonField.Country)]
    [InlineData(PersonField.Note)]
    public async Task GetFilteredPeople_MissingFieldValue_ReturnsEmptyList(PersonField field)
    {
        await AddValidPerson("John");

        List<PersonResponse> response = await _peopleService.GetFilteredPeople(field, "a");

        Assert.Empty(response);
    }

    [Fact]
    public async Task GetFilteredPeople_DeletedCountry_ReturnsEmptyList()
    {
        CountryResponse poland = await AddValidCountry("Poland");
        await AddValidPerson(CreateFullRequest(poland.Id));
        await _countriesService.DeleteCountry(poland.Id);

        List<PersonResponse> response = await _peopleService.GetFilteredPeople(PersonField.Country, "Poland");

        Assert.Empty(response);
    }

    [Fact]
    public async Task GetFilteredPeople_GenderDisplayName_ReturnsMatchingPerson()
    {
        PersonResponse alex = await AddValidPerson(
            new PersonAddRequest { Name = "Alex", Gender = Gender.NonBinary }
        );

        List<PersonResponse> response = await _peopleService.GetFilteredPeople(PersonField.Gender, "non-b");

        Assert.Equal(alex, Assert.Single(response));
    }
    #endregion

    #region SortPeople
    [Theory]
    [MemberData(nameof(AscendingOrders))]
    public async Task SortPeople_Ascending_ReturnsPeopleInAscendingOrder(PersonField field, string[] expectedNames)
    {
        List<PersonResponse> people = await AddPeopleToSort();

        List<PersonResponse> response = await _peopleService.SortPeople(people, field, SortOrder.Asc);

        Assert.Equal(expectedNames, response.Select(p => p.Name));
    }

    [Theory]
    [MemberData(nameof(AscendingOrders))]
    public async Task SortPeople_Descending_ReturnsPeopleInDescendingOrder(PersonField field, string[] expectedNames)
    {
        List<PersonResponse> people = await AddPeopleToSort();

        List<PersonResponse> response = await _peopleService.SortPeople(people, field, SortOrder.Desc);

        Assert.Equal(Enumerable.Reverse(expectedNames), response.Select(p => p.Name));
    }

    [Theory]
    [InlineData(PersonField.Surname)]
    [InlineData(PersonField.Gender)]
    [InlineData(PersonField.BirthDate)]
    [InlineData(PersonField.EmailAddress)]
    [InlineData(PersonField.PhoneNumber)]
    [InlineData(PersonField.HomeAddress)]
    [InlineData(PersonField.Country)]
    [InlineData(PersonField.Note)]
    public async Task SortPeople_MissingFieldValue_IsAlwaysLast(PersonField field)
    {
        (PersonResponse anna, PersonResponse john) = await AddAnnaAndJohn();
        PersonResponse peter = await AddValidPerson("Peter");

        List<PersonResponse> ascending = await _peopleService.SortPeople([peter, anna, john], field, SortOrder.Asc);
        List<PersonResponse> descending = await _peopleService.SortPeople([peter, anna, john], field, SortOrder.Desc);

        Assert.Equal(peter, ascending[^1]);
        Assert.Equal(peter, descending[^1]);
    }

    [Theory]
    [InlineData(SortOrder.Asc)]
    [InlineData(SortOrder.Desc)]
    public async Task SortPeople_EqualValues_KeepsOriginalOrder(SortOrder order)
    {
        PersonResponse first = await AddValidPerson("John");
        PersonResponse second = await AddValidPerson("John");

        List<PersonResponse> response = await _peopleService.SortPeople([second, first], PersonField.Name, order);

        List<PersonResponse> expected = [second, first];
        Assert.Equal(expected, response);
    }

    [Fact]
    public async Task SortPeople_ValidRequest_DoesNotModifyOriginalList()
    {
        List<PersonResponse> people = await AddPeopleToSort();
        List<PersonResponse> original = [.. people];

        List<PersonResponse> response = await _peopleService.SortPeople(people, PersonField.Name, SortOrder.Asc);

        Assert.NotSame(people, response);
        Assert.Equal(original, people);
    }

    [Fact]
    public async Task SortPeople_EmptyList_ReturnsEmptyList()
    {
        await AddValidPerson("John");

        List<PersonResponse> response = await _peopleService.SortPeople([], PersonField.Name, SortOrder.Asc);

        Assert.Empty(response);
    }

    [Theory]
    [InlineData((PersonField)99, SortOrder.Asc)]
    [InlineData(PersonField.Name, (SortOrder)99)]
    public async Task SortPeople_UndefinedArgument_ReturnsEmptyList(PersonField field, SortOrder order)
    {
        List<PersonResponse> people = await AddPeopleToSort();

        List<PersonResponse> response = await _peopleService.SortPeople(people, field, order);

        Assert.Empty(response);
    }

    [Fact]
    public async Task SortPeople_NullList_ThrowsArgumentNullException()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(async () =>
        {
            await _peopleService.SortPeople(null!, PersonField.Name, SortOrder.Asc);
        });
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

    private Task<PersonResponse> AddValidPerson(string name) =>
        AddValidPerson(new PersonAddRequest { Name = name });

    private async Task<PersonResponse> AddValidPerson(PersonAddRequest request)
    {
        PersonResponse? response = await _peopleService.AddPerson(request);
        Assert.NotNull(response);

        return response;
    }

    private async Task<(PersonResponse Anna, PersonResponse John)> AddAnnaAndJohn()
    {
        CountryResponse poland = await AddValidCountry("Poland");
        CountryResponse usa = await AddValidCountry("USA");

        PersonResponse anna = await AddValidPerson(CreateFullRequest(poland.Id));
        PersonResponse john = await AddValidPerson(new PersonAddRequest
        {
            Name = "John",
            Surname = "Smith",
            Gender = Gender.Male,
            BirthDate = new DateOnly(1985, 11, 3),
            EmailAddress = "john@test.org",
            PhoneNumber = "+1 987 654 321",
            HomeAddress = "2 Oak Avenue",
            CountryId = usa.Id,
            Note = "Colleague"
        });

        return (anna, john);
    }

    private async Task<List<PersonResponse>> AddPeopleToSort()
    {
        CountryResponse spain = await AddValidCountry("Spain");
        CountryResponse canada = await AddValidCountry("Canada");
        CountryResponse poland = await AddValidCountry("Poland");

        return
        [
            await AddValidPerson(new PersonAddRequest
            {
                Name = "Anna",
                Surname = "Young",
                Gender = Gender.Male,
                BirthDate = new DateOnly(1995, 3, 10),
                EmailAddress = "c@example.com",
                PhoneNumber = "222",
                HomeAddress = "B Street",
                CountryId = spain.Id,
                Note = "gamma"
            }),
            await AddValidPerson(new PersonAddRequest
            {
                Name = "Carl",
                Surname = "miller",
                Gender = Gender.Female,
                BirthDate = new DateOnly(1988, 12, 24),
                EmailAddress = "B@example.com",
                PhoneNumber = "111",
                HomeAddress = "A Street",
                CountryId = poland.Id,
                Note = "Beta"
            }),
            await AddValidPerson(new PersonAddRequest
            {
                Name = "Bob",
                Surname = "Adams",
                Gender = Gender.NonBinary,
                BirthDate = new DateOnly(2001, 7, 1),
                EmailAddress = "a@example.com",
                PhoneNumber = "333",
                HomeAddress = "C Street",
                CountryId = canada.Id,
                Note = "alpha"
            })
        ];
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
}
