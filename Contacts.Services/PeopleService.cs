using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Contacts.DataAccess;
using Contacts.DataAccess.MockData;
using Contacts.Entities;
using Contacts.Services.Extensions;
using Contacts.ServiceContracts;
using Contacts.Dtos.People;
using Contacts.Dtos.Enums;
using Contacts.Dtos.Validation;
using Contacts.Dtos.Formatting;

namespace Contacts.Services;

public class PeopleService(
    ContactsDbContext db,
    ICountriesService countriesService
) : IPeopleService
{
    private readonly ContactsDbContext _db = db;

    private readonly ICountriesService _countriesService = countriesService;

    public async Task<PersonResponse?> GetPersonById(Guid id)
    {
        Person? person = await _db.Person.FindAsync(id);
        return person?.ToPersonResponse();
    }

    private record PersonToDisplay(
        PersonResponse Person,
        string? GenderToDisplay,
        string? BirthDateToDisplay,
        string? PhoneNumberToDisplay,
        string? CountryName
    );

    public async Task<List<PersonResponse>> GetPeople(
        PersonField filterField = PersonField.Name,
        string? filterTerm = null,
        PersonField sortField = PersonField.Name,
        SortOrder sortOrder = SortOrder.Asc
    )
    {
        List<PersonToDisplay> people = [];

        List<Person> person = await _db.Person.Include(p => p.Country).ToListAsync();
        foreach (Person p in person)
        {
            PersonResponse response = p.ToPersonResponse();
            people.Add(
                new(
                    response,
                    response.Gender is Gender gender ?
                        FormattingHelper.GenderToDisplay(gender) : null,
                    response.BirthDate is DateOnly birthDate ?
                        FormattingHelper.BirthDateToDisplay(birthDate) : null,
                    response.PhoneNumber is string phoneNumber ?
                        FormattingHelper.PhoneNumberToDisplay(phoneNumber, p.Country?.PhoneCode) : null,
                    p.Country?.Name
                )
            );
        }

        people = FilterPeople(people, filterField, filterTerm);

        people = SortPeople(people, sortField, sortOrder);

        return [.. people.Select(p => p.Person)];
    }

    private static List<PersonToDisplay> FilterPeople(
        List<PersonToDisplay> people,
        PersonField filterField,
        string? filterTerm
    )
    {
        if (string.IsNullOrEmpty(filterTerm)) return people;

        bool matches(string? field) =>
            field?.Contains(filterTerm, StringComparison.OrdinalIgnoreCase) == true;
        return filterField switch
        {
            PersonField.Name => [.. people.Where(p => matches(p.Person.Name))],
            PersonField.Surname => [.. people.Where(p => matches(p.Person.Surname))],
            PersonField.Gender => [.. people.Where(p => matches(p.GenderToDisplay))],
            PersonField.BirthDate => [.. people.Where(p => matches(p.BirthDateToDisplay))],
            PersonField.EmailAddress => [.. people.Where(p => matches(p.Person.EmailAddress))],
            PersonField.PhoneNumber => [.. people.Where(p => matches(p.PhoneNumberToDisplay))],
            PersonField.HomeAddress => [.. people.Where(p => matches(p.Person.HomeAddress))],
            PersonField.Country => [.. people.Where(p => matches(p.CountryName))],
            PersonField.Note => [.. people.Where(p => matches(p.Person.Note))],
            _ => people
        };
    }

    private static List<PersonToDisplay> SortPeople(
        List<PersonToDisplay> people,
        PersonField sortField,
        SortOrder sortOrder
    )
    {
        List<PersonToDisplay> sorted(Func<PersonToDisplay, string?> keySelector) => sortOrder switch
        {
            SortOrder.Asc => [.. people
                .OrderBy(p => string.IsNullOrWhiteSpace(keySelector(p)))
                .ThenBy(keySelector, StringComparer.OrdinalIgnoreCase)],
            SortOrder.Desc => [.. people
                .OrderBy(p => string.IsNullOrWhiteSpace(keySelector(p)))
                .ThenByDescending(keySelector, StringComparer.OrdinalIgnoreCase)],
            _ => people
        };
        return sortField switch
        {
            PersonField.Name => sorted(p => p.Person.Name),
            PersonField.Surname => sorted(p => p.Person.Surname),
            PersonField.Gender => sorted(p => p.GenderToDisplay),
            PersonField.BirthDate => sorted(p => p.BirthDateToDisplay),
            PersonField.EmailAddress => sorted(p => p.Person.EmailAddress),
            PersonField.PhoneNumber => sorted(p => p.PhoneNumberToDisplay),
            PersonField.HomeAddress => sorted(p => p.Person.HomeAddress),
            PersonField.Country => sorted(p => p.CountryName),
            PersonField.Note => sorted(p => p.Person.Note),
            _ => people
        };
    }

    public async Task<PersonResponse?> AddPerson(PersonAddRequest request)
    {
        ValidationHelper.ValidateModel(request);

        if (request.CountryId is Guid countryId &&
            await _countriesService.GetCountryById(countryId) == null)
            return null;

        Person person = request.ToPerson();

        _db.Person.Add(person);
        
        await _db.SaveChangesAsync();

        return person.ToPersonResponse();
    }

    public async Task<PersonResponse?> EditPerson(PersonEditRequest request)
    {
        ValidationHelper.ValidateModel(request);

        if (request.CountryId is Guid countryId &&
            await _countriesService.GetCountryById(countryId) == null)
            return null;

        Person? person = await _db.Person.FindAsync(request.Id);
        if (person == null) return null;

        _db.Entry(person).CurrentValues.SetValues(request.ToPerson());

        await _db.SaveChangesAsync();

        return person.ToPersonResponse();
    }

    public async Task<bool> DeletePerson(Guid id)
    {
        Person? person = await _db.Person.FindAsync(id);
        if (person == null) return false;

        _db.Person.Remove(person);

        await _db.SaveChangesAsync();

        return true;
    }

    public async Task ResetMockData()
    {
        using IDbContextTransaction transaction = await _db.Database.BeginTransactionAsync();

        await _db.Person.ExecuteDeleteAsync();

        _db.Person.AddRange(JsonParser.GetPerson());

        await _db.SaveChangesAsync();

        await transaction.CommitAsync();
    }
}
