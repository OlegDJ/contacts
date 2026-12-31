// This file was written with the assistance of an AI model.

using AutoFixture;
using FluentAssertions;
using Contacts.DataAccess;
using Contacts.Entities;
using Contacts.Services;
using Contacts.ServiceContracts;
using Contacts.Dtos.People;
using Contacts.Dtos.Countries;
using Contacts.Dtos.Enums;
using Contacts.Tests.DataAccess;

namespace Contacts.Tests.Services;

public class PeopleServiceTests : TestsBase
{
#pragma warning disable CA1859
    private readonly ICountriesService _countriesService;

    private readonly IPeopleService _peopleService;
#pragma warning restore CA1859

    public PeopleServiceTests()
    {
        ContactsDbContext db = CreateContext();

        _countriesService = new CountriesService(CreateContext());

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

    #region Fake DataAccess
    [Fact]
    public async Task EditPerson_ValidRequest_ChangesAreSavedToDatabase()
    {
        PersonResponse john = await AddValidPerson("John");

        await _peopleService.EditPerson(new() { Id = john.Id, Name = "Peter" });

        Person? stored = await FindStored<Person>(john.Id);
        stored.Should().NotBeNull();
        stored!.Name.Should().Be("Peter");
    }

    [Fact]
    public async Task DeleteCountry_AssignedToPerson_ClearsPersonCountryId()
    {
        CountryResponse poland = await AddValidCountry("Poland");
        PersonResponse anna = await AddValidPerson(CreateAnnaRequest(poland.Id));

        await _countriesService.DeleteCountry(poland.Id);

        Person? stored = await FindStored<Person>(anna.Id);
        stored.Should().NotBeNull();
        stored!.CountryId.Should().BeNull();
    }
    #endregion

    #region GetPersonById
    [Fact]
    public async Task GetPersonById_UnknownId_ReturnsNull()
    {
        await AddValidPerson();

        PersonResponse? response = await _peopleService.GetPersonById(Guid.NewGuid());

        response.Should().BeNull();
    }

    [Fact]
    public async Task GetPersonById_ExistingId_ReturnsMatchingPerson()
    {
        await AddValidPerson();
        PersonResponse person = await AddValidPerson();

        PersonResponse? response = await _peopleService.GetPersonById(person.Id);

        response.Should().Be(person);
    }

    [Theory]
    [InlineData("Unknown")]
    [InlineData("99")]
    public async Task GetPersonById_InvalidStoredGender_ThrowsInvalidOperationException(string gender)
    {
        Person person = new() { Id = Guid.NewGuid(), Name = "John", Gender = gender };
        using ContactsDbContext db = CreateContext();
        db.Person.Add(person);
        await db.SaveChangesAsync(TestContext.Current.CancellationToken);

        Func<Task> act = () => _peopleService.GetPersonById(person.Id);

        await act.Should().ThrowExactlyAsync<InvalidOperationException>();
    }
    #endregion

    #region GetPeople
    [Fact]
    public async Task GetPeople_NoPeople_ReturnsEmptyList()
    {
        List<PersonResponse> response = await _peopleService.GetPeople();

        response.Should().BeEmpty();
    }

    [Fact]
    public async Task GetPeople_MultiplePeople_ReturnsAllOfThem()
    {
        PersonResponse first = await AddValidPerson();
        PersonResponse second = await AddValidPerson();

        List<PersonResponse> response = await _peopleService.GetPeople();

        response.Should().BeEquivalentTo([first, second]);
    }
    #endregion
    
    #region GetPeople Filtering
    [Theory]
    [InlineData(PersonField.Name, "nn")]
    [InlineData(PersonField.Surname, "WALSK")]
    [InlineData(PersonField.Gender, "fem")]
    [InlineData(PersonField.Gender, "she/her")]
    [InlineData(PersonField.BirthDate, "1990-05")]
    [InlineData(PersonField.EmailAddress, "ANNA@")]
    [InlineData(PersonField.PhoneNumber, "123 456")]
    [InlineData(PersonField.HomeAddress, "main")]
    [InlineData(PersonField.Country, "pol")]
    [InlineData(PersonField.Note, "rien")]
    public async Task GetPeople_PartialTerm_ReturnsOnlyMatchingPerson(PersonField field, string term)
    {
        (PersonResponse anna, _) = await AddAnnaAndJohn();

        List<PersonResponse> response = await _peopleService.GetPeople(field, term);

        response.Should().Equal(anna);
    }

    [Theory]
    [InlineData(PersonField.Name, "n")]
    [InlineData(PersonField.Gender, "ale")]
    [InlineData((PersonField)99, "Anna")]
    public async Task GetPeople_MatchingAllOrUndefinedField_ReturnsEveryone(PersonField field, string term)
    {
        (PersonResponse anna, PersonResponse john) = await AddAnnaAndJohn();

        List<PersonResponse> response = await _peopleService.GetPeople(field, term);

        response.Should().Equal(anna, john);
    }

    [Theory]
    [InlineData(PersonField.Name, "Peter")]
    [InlineData(PersonField.Gender, "other")]
    [InlineData(PersonField.BirthDate, "20.05.1990")]
    public async Task GetPeople_NoMatch_ReturnsEmptyList(PersonField field, string term)
    {
        await AddAnnaAndJohn();

        List<PersonResponse> response = await _peopleService.GetPeople(field, term);

        response.Should().BeEmpty();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public async Task GetPeople_MissingTerm_ReturnsEveryone(string? term)
    {
        PersonResponse person = await AddValidPerson();

        List<PersonResponse> response = await _peopleService.GetPeople(filterTerm: term);

        response.Should().Equal(person);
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
    public async Task GetPeople_MissingFieldValue_ReturnsEmptyList(PersonField field)
    {
        await AddValidPerson("John");

        List<PersonResponse> response = await _peopleService.GetPeople(field, "a");

        response.Should().BeEmpty();
    }

    [Fact]
    public async Task GetPeople_PhoneCodeTerm_MatchesDisplayedNumber()
    {
        CountryResponse? poland = await _countriesService.AddCountry(new() { Name = "Poland", PhoneCode = "+48" });
        PersonResponse anna = await AddValidPerson(
            new PersonAddRequest { Name = "Anna", PhoneNumber = "123456789", CountryId = poland!.Id }
        );

        List<PersonResponse> response = await _peopleService.GetPeople(PersonField.PhoneNumber, "+48 123 456");

        response.Should().Equal(anna);
    }

    [Fact]
    public async Task GetPeople_DeletedCountry_ReturnsEmptyList()
    {
        CountryResponse poland = await AddValidCountry("Poland");
        await AddValidPerson(CreateAnnaRequest(poland.Id));
        await _countriesService.DeleteCountry(poland.Id);

        List<PersonResponse> response = await _peopleService.GetPeople(PersonField.Country, "Poland");

        response.Should().BeEmpty();
    }
    #endregion

    #region GetPeople Sorting
    [Theory]
    [MemberData(nameof(AscendingOrders))]
    public async Task GetPeople_Ascending_ReturnsPeopleInAscendingOrder(PersonField field, string[] expectedNames)
    {
        await AddPeopleToSort();

        List<PersonResponse> response = await _peopleService.GetPeople(sortField: field);

        response.Select(p => p.Name).Should().Equal(expectedNames);
    }

    [Theory]
    [MemberData(nameof(AscendingOrders))]
    public async Task GetPeople_Descending_ReturnsPeopleInDescendingOrder(PersonField field, string[] expectedNames)
    {
        await AddPeopleToSort();

        List<PersonResponse> response = await _peopleService.GetPeople(sortField: field, sortOrder: SortOrder.Desc);

        response.Select(p => p.Name).Should().Equal(Enumerable.Reverse(expectedNames));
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
    public async Task GetPeople_SortByMissingValue_IsAlwaysLast(PersonField field)
    {
        await AddAnnaAndJohn();
        PersonResponse peter = await AddValidPerson("Peter");

        List<PersonResponse> ascending = await _peopleService.GetPeople(sortField: field);
        List<PersonResponse> descending = await _peopleService.GetPeople(sortField: field, sortOrder: SortOrder.Desc);

        ascending.Should().EndWith(peter);
        descending.Should().EndWith(peter);
    }

    [Theory]
    [InlineData((PersonField)99, SortOrder.Asc)]
    [InlineData(PersonField.Name, (SortOrder)99)]
    public async Task GetPeople_UndefinedSortArgument_ReturnsEveryone(PersonField field, SortOrder order)
    {
        List<PersonResponse> people = await AddPeopleToSort();

        List<PersonResponse> response = await _peopleService.GetPeople(sortField: field, sortOrder: order);

        response.Should().BeEquivalentTo(people);
    }

    [Fact]
    public async Task GetPeople_AgeTerm_AccountsForUpcomingBirthday()
    {
        DateOnly today = DateOnly.FromDateTime(DateTime.Today);
        await AddValidPerson(new PersonAddRequest { Name = "Anna", BirthDate = today.AddYears(-30) });
        PersonResponse john = await AddValidPerson(
            new PersonAddRequest { Name = "John", BirthDate = today.AddYears(-30).AddDays(1) }
        );

        List<PersonResponse> response = await _peopleService.GetPeople(PersonField.BirthDate, "(29)");

        response.Should().Equal(john);
    }

    [Fact]
    public async Task GetPeople_NumberWithPlus_DoesNotAddPhoneCode()
    {
        CountryResponse poland = await AddValidCountry("Poland", "+48");
        await AddValidPerson(
            new PersonAddRequest { Name = "John", PhoneNumber = "+1 987 654 321", CountryId = poland.Id }
        );

        List<PersonResponse> response = await _peopleService.GetPeople(PersonField.PhoneNumber, "+48");

        response.Should().BeEmpty();
    }

    [Fact]
    public async Task GetPeople_SortByPhoneNumber_IncludesPhoneCode()
    {
        CountryResponse poland = await AddValidCountry("Poland", "+48");
        CountryResponse usa = await AddValidCountry("USA", "+1");
        PersonResponse anna = await AddValidPerson(
            new PersonAddRequest { Name = "Anna", PhoneNumber = "111", CountryId = poland.Id }
        );
        PersonResponse john = await AddValidPerson(
            new PersonAddRequest { Name = "John", PhoneNumber = "999", CountryId = usa.Id }
        );

        List<PersonResponse> response = await _peopleService.GetPeople(sortField: PersonField.PhoneNumber);

        response.Should().Equal(john, anna);
    }

    [Fact]
    public async Task GetPeople_FilterAndSort_AppliesBoth()
    {
        (PersonResponse anna, PersonResponse john) = await AddAnnaAndJohn();
        await AddValidPerson("Peter");

        List<PersonResponse> response = await _peopleService.GetPeople(
            PersonField.Name, "n", PersonField.Name, SortOrder.Desc
        );

        response.Should().Equal(john, anna);
    }
    #endregion

    #region AddPerson
    [Fact]
    public async Task AddPerson_NullRequest_ThrowsArgumentNullException()
    {
        Func<Task> act = () => _peopleService.AddPerson(null!);

        await act.Should().ThrowExactlyAsync<ArgumentNullException>();
    }

    [Theory]
    [MemberData(nameof(InvalidRequests))]
    public async Task AddPerson_InvalidRequest_ThrowsArgumentExceptionAndDoesNotStorePerson(PersonAddRequest request)
    {
        Func<Task> act = () => _peopleService.AddPerson(request);

        await act.Should().ThrowExactlyAsync<ArgumentException>();
        (await _peopleService.GetPeople()).Should().BeEmpty();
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

        response.Should().BeEquivalentTo(request);
    }

    [Fact]
    public async Task AddPerson_AllFields_ReturnsPersonWithGeneratedId()
    {
        CountryResponse country = await AddValidCountry("Poland");
        PersonAddRequest request = Fixture.Create<PersonAddRequest>() with { CountryId = country.Id };

        PersonResponse? response = await _peopleService.AddPerson(request);

        response.Should().BeEquivalentTo(request);
        response!.Id.Should().NotBeEmpty();
    }

    [Fact]
    public async Task AddPerson_OnlyName_ReturnsPersonWithNullOptionalFields()
    {
        PersonAddRequest request = new() { Name = "John" };

        PersonResponse? response = await _peopleService.AddPerson(request);

        response.Should().BeEquivalentTo(request);
    }

    [Fact]
    public async Task AddPerson_PaddedFields_ReturnsTrimmedPerson()
    {
        PersonAddRequest request = Fixture.Create<PersonAddRequest>();
        PersonAddRequest padded = request with
        {
            Name = $"  {request.Name}  ",
            Surname = $"  {request.Surname}  ",
            EmailAddress = $"  {request.EmailAddress}  ",
            PhoneNumber = $"  {request.PhoneNumber}  ",
            HomeAddress = $"  {request.HomeAddress}  ",
            Note = $"  {request.Note}  "
        };

        PersonResponse? response = await _peopleService.AddPerson(padded);

        response.Should().BeEquivalentTo(request);
    }

    [Theory]
    [InlineData(Gender.Male)]
    [InlineData(Gender.Female)]
    [InlineData(Gender.NonBinary)]
    [InlineData(Gender.Other)]
    public async Task AddPerson_DefinedGender_ReturnsSameGender(Gender gender)
    {
        PersonResponse response = await AddValidPerson(
            Fixture.Create<PersonAddRequest>() with { Gender = gender }
        );

        response.Gender.Should().Be(gender);
    }

    [Fact]
    public async Task AddPerson_ValidRequest_PersonCanBeRetrievedById()
    {
        PersonResponse added = await AddValidPerson();

        PersonResponse? response = await _peopleService.GetPersonById(added.Id);

        response.Should().Be(added);
    }

    [Fact]
    public async Task AddPerson_SameData_AddsBothWithUniqueIds()
    {
        PersonAddRequest request = Fixture.Create<PersonAddRequest>();

        PersonResponse first = await AddValidPerson(request);
        PersonResponse second = await AddValidPerson(request);

        second.Id.Should().NotBe(first.Id);
        (await _peopleService.GetPeople()).Should().HaveCount(2);
    }

    [Fact]
    public async Task AddPerson_UnknownCountryId_ReturnsNullAndDoesNotStorePerson()
    {
        PersonAddRequest request = Fixture.Create<PersonAddRequest>() with { CountryId = Guid.NewGuid() };

        PersonResponse? response = await _peopleService.AddPerson(request);

        response.Should().BeNull();
        (await _peopleService.GetPeople()).Should().BeEmpty();
    }

    [Fact]
    public async Task AddPerson_DeletedCountryId_ReturnsNull()
    {
        CountryResponse poland = await AddValidCountry("Poland");
        await _countriesService.DeleteCountry(poland.Id);

        PersonResponse? response = await _peopleService.AddPerson(
            new() { Name = "John", CountryId = poland.Id }
        );

        response.Should().BeNull();
    }
    #endregion

    #region EditPerson
    [Fact]
    public async Task EditPerson_NullRequest_ThrowsArgumentNullException()
    {
        Func<Task> act = () => _peopleService.EditPerson(null!);

        await act.Should().ThrowExactlyAsync<ArgumentNullException>();
    }

    [Theory]
    [MemberData(nameof(InvalidRequests))]
    public async Task EditPerson_InvalidRequest_ThrowsArgumentExceptionAndKeepsOriginal(PersonAddRequest invalid)
    {
        PersonResponse person = await AddValidPerson();
        PersonEditRequest request = ToEditRequest(person.Id, invalid);

        Func<Task> act = () => _peopleService.EditPerson(request);

        await act.Should().ThrowExactlyAsync<ArgumentException>();
        (await _peopleService.GetPersonById(person.Id)).Should().Be(person);
    }

    [Fact]
    public async Task EditPerson_UnknownId_ReturnsNullAndDoesNotAddPerson()
    {
        PersonResponse person = await AddValidPerson();

        PersonResponse? response = await _peopleService.EditPerson(
            new() { Id = Guid.NewGuid(), Name = "Anna" }
        );

        response.Should().BeNull();
        (await _peopleService.GetPeople()).Should().Equal(person);
    }

    [Fact]
    public async Task EditPerson_UnknownCountryId_ReturnsNullAndKeepsOriginal()
    {
        PersonResponse person = await AddValidPerson();

        PersonResponse? response = await _peopleService.EditPerson(
            new() { Id = person.Id, Name = "Anna", CountryId = Guid.NewGuid() }
        );

        response.Should().BeNull();
        (await _peopleService.GetPersonById(person.Id)).Should().Be(person);
    }

    [Fact]
    public async Task EditPerson_ValidRequest_UpdatesAllFields()
    {
        PersonResponse person = await AddValidPerson();
        CountryResponse country = await AddValidCountry("Poland");
        PersonEditRequest request = ToEditRequest(
            person.Id,
            Fixture.Create<PersonAddRequest>() with { CountryId = country.Id }
        );

        PersonResponse? response = await _peopleService.EditPerson(request);

        response.Should().BeEquivalentTo(request);
        (await _peopleService.GetPersonById(person.Id)).Should().Be(response);
    }

    [Fact]
    public async Task EditPerson_NoOptionalFields_ClearsExistingValues()
    {
        CountryResponse poland = await AddValidCountry("Poland");
        PersonResponse anna = await AddValidPerson(CreateAnnaRequest(poland.Id));
        PersonEditRequest request = new() { Id = anna.Id, Name = "Anna" };

        PersonResponse? response = await _peopleService.EditPerson(request);

        response.Should().BeEquivalentTo(request);
    }

    [Fact]
    public async Task EditPerson_ValidRequest_DoesNotAffectOtherPeople()
    {
        PersonResponse edited = await AddValidPerson();
        PersonResponse other = await AddValidPerson();

        await _peopleService.EditPerson(new() { Id = edited.Id, Name = "Peter" });

        (await _peopleService.GetPersonById(other.Id)).Should().Be(other);
    }

    [Fact]
    public async Task EditPerson_DeletedPersonId_ReturnsNull()
    {
        PersonResponse person = await AddValidPerson();
        await _peopleService.DeletePerson(person.Id);

        PersonResponse? response = await _peopleService.EditPerson(
            new() { Id = person.Id, Name = "Anna" }
        );

        response.Should().BeNull();
    }
    #endregion

    #region DeletePerson
    [Fact]
    public async Task DeletePerson_UnknownId_ReturnsFalseAndKeepsPeople()
    {
        PersonResponse person = await AddValidPerson();

        bool result = await _peopleService.DeletePerson(Guid.NewGuid());

        result.Should().BeFalse();
        (await _peopleService.GetPeople()).Should().Equal(person);
    }

    [Fact]
    public async Task DeletePerson_ExistingId_RemovesOnlyThatPerson()
    {
        PersonResponse deleted = await AddValidPerson();
        PersonResponse kept = await AddValidPerson();

        bool result = await _peopleService.DeletePerson(deleted.Id);

        result.Should().BeTrue();
        (await _peopleService.GetPeople()).Should().Equal(kept);
    }
    #endregion

    private Task<PersonResponse> AddValidPerson(string name) =>
        AddValidPerson(new PersonAddRequest { Name = name });

    private async Task<PersonResponse> AddValidPerson(PersonAddRequest? request = null)
    {
        PersonResponse? response = await _peopleService.AddPerson(
            request ?? Fixture.Create<PersonAddRequest>()
        );
        response.Should().NotBeNull();

        return response!;
    }

    private async Task<(PersonResponse Anna, PersonResponse John)> AddAnnaAndJohn()
    {
        CountryResponse poland = await AddValidCountry("Poland");
        CountryResponse usa = await AddValidCountry("USA");

        PersonResponse anna = await AddValidPerson(CreateAnnaRequest(poland.Id));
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

    private async Task<CountryResponse> AddValidCountry(string name, string? phoneCode = null)
    {
        CountryResponse? response = await _countriesService.AddCountry(
            new() { Name = name, PhoneCode = phoneCode }
        );
        response.Should().NotBeNull();

        return response!;
    }

    private static PersonAddRequest CreateAnnaRequest(Guid countryId) =>
        new()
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

    private static PersonEditRequest ToEditRequest(Guid id, PersonRequest request) =>
        new()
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
