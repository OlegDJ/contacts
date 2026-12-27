using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Contacts.DataAccess;
using Contacts.DataAccess.MockData;
using Contacts.Entities;
using Contacts.Services.Extensions;
using Contacts.ServiceContracts;
using Contacts.Dtos.People;
using Contacts.Dtos.Countries;
using Contacts.Dtos.Enums;
using Contacts.Dtos.Validation;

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

    public async Task<List<PersonResponse>> GetAllPeople() =>
        await _db.Person.Select(p => p.ToPersonResponse()).ToListAsync();

    public async Task<List<PersonResponse>> GetFilteredPeople(
        PersonField filterField,
        string filterTerm
    )
    {
        if (string.IsNullOrEmpty(filterTerm)) return [];

        List<PersonResponse> people = await GetAllPeople();
        List<CountryResponse> countries = filterField == PersonField.Country ?
            await _countriesService.GetAllCountries() : [];

        bool matches(string? field) =>
            field?.Contains(filterTerm, StringComparison.OrdinalIgnoreCase) == true;
        return filterField switch
        {
            PersonField.Name => [.. people.Where(p => matches(p.Name))],
            PersonField.Surname => [.. people.Where(p => matches(p.Surname))],
            PersonField.Gender => [.. people.Where(p =>
                p.Gender is Gender gender && DisplayEnums.Genders[gender]
                    .StartsWith(filterTerm, StringComparison.OrdinalIgnoreCase))],
            PersonField.BirthDate => [.. people.Where(p =>
                matches(p.BirthDate?.ToString("yyyy-MM-dd"))
            )],
            PersonField.EmailAddress => [.. people.Where(p => matches(p.EmailAddress))],
            PersonField.PhoneNumber => [.. people.Where(p => matches(p.PhoneNumber))],
            PersonField.HomeAddress => [.. people.Where(p => matches(p.HomeAddress))],
            PersonField.Country => [.. people.Where(p =>
                matches(countries.FirstOrDefault(c => c.Id == p.CountryId)?.Name)
            )],
            PersonField.Note => [.. people.Where(p => matches(p.Note))],
            _ => []
        };
    }

    public async Task<List<PersonResponse>> SortPeople(
        List<PersonResponse> people,
        PersonField sortField,
        SortOrder sortOrder
    )
    {
        List<CountryResponse> countries = sortField == PersonField.Country ?
            await _countriesService.GetAllCountries() : [];

        List<PersonResponse> sorted(Func<PersonResponse, string?> keySelector) => sortOrder switch
        {
            SortOrder.Asc => [.. people
                .OrderBy(p => string.IsNullOrWhiteSpace(keySelector(p)))
                .ThenBy(keySelector, StringComparer.OrdinalIgnoreCase)],
            SortOrder.Desc => [.. people
                .OrderBy(p => string.IsNullOrWhiteSpace(keySelector(p)))
                .ThenByDescending(keySelector, StringComparer.OrdinalIgnoreCase)],
            _ => []
        };
        return sortField switch
        {
            PersonField.Name => sorted(p => p.Name),
            PersonField.Surname => sorted(p => p.Surname),
            PersonField.Gender => sorted(p =>
                p.Gender is Gender gender ? DisplayEnums.Genders[gender] : null
            ),
            PersonField.BirthDate => sorted(p => p.BirthDate?.ToString("yyyy-MM-dd")),
            PersonField.EmailAddress => sorted(p => p.EmailAddress),
            PersonField.PhoneNumber => sorted(p => p.PhoneNumber),
            PersonField.HomeAddress => sorted(p => p.HomeAddress),
            PersonField.Country => sorted(p =>
                countries.FirstOrDefault(c => c.Id == p.CountryId)?.Name
            ),
            PersonField.Note => sorted(p => p.Note),
            _ => []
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
