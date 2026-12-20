using Contacts.Services.Extensions;
using Contacts.Services.Parsing;
using Contacts.ServiceContracts;
using Contacts.Entities;
using Contacts.Dtos.People;
using Contacts.Dtos.Countries;
using Contacts.Dtos.Enums;
using Contacts.Dtos.Validation;

namespace Contacts.Services;

public class PeopleService(
    ICountriesService countriesService,
    bool loadMockData = true
) : IPeopleService
{
    private const string MOCK_DATA_FILE_PATH = "./MockData/people.json";

    private readonly List<Person> _people = loadMockData ?
        JsonParser.FileToList<Person>(MOCK_DATA_FILE_PATH) : [];

    private readonly ICountriesService _countriesService = countriesService;

    public async Task<PersonResponse?> GetPersonById(Guid id) =>
        _people.FirstOrDefault(p => p.Id == id)?.ToPersonResponse();

    public async Task<List<PersonResponse>> GetAllPeople() =>
        [.. _people.Select(p => p.ToPersonResponse())];

    public async Task<List<PersonResponse>> GetFilteredPeople(
        PersonField filterField,
        string filterTerm
    )
    {
        if (string.IsNullOrEmpty(filterTerm)) return [];

        List<PersonResponse> people = await GetAllPeople();
        List<CountryResponse> countries = await _countriesService.GetAllCountries();

        bool matches(string? field) =>
            field?.Contains(filterTerm, StringComparison.OrdinalIgnoreCase) == true;
        return filterField switch
        {
            PersonField.Name => [.. people.Where(p => matches(p.Name))],
            PersonField.Surname => [.. people.Where(p => matches(p.Surname))],
            PersonField.Gender => [.. people.Where(p => p.Gender?
                .ToString()
                .StartsWith(filterTerm, StringComparison.OrdinalIgnoreCase) == true)],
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
        List<CountryResponse> countries = await _countriesService.GetAllCountries();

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
            PersonField.Gender => sorted(p => p.Gender.ToString()),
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
        person.Id = Guid.NewGuid();

        _people.Add(person);

        return person.ToPersonResponse();
    }

    public async Task<PersonResponse?> EditPerson(PersonEditRequest request)
    {
        ValidationHelper.ValidateModel(request);

        if (request.CountryId is Guid countryId &&
            await _countriesService.GetCountryById(countryId) == null)
            return null;

        Person? person = _people.FirstOrDefault(p => p.Id == request.Id);
        if (person == null) return null;

        person.Name = request.Name;
        person.Surname = request.Surname;
        person.Gender = request.Gender?.ToString();
        person.BirthDate = request.BirthDate;
        person.EmailAddress = request.EmailAddress;
        person.PhoneNumber = request.PhoneNumber;
        person.HomeAddress = request.HomeAddress;
        person.CountryId = request.CountryId;
        person.Note = request.Note;

        return person.ToPersonResponse();
    }

    public async Task<bool> DeletePerson(Guid id) =>
        _people.RemoveAll(p => p.Id == id) > 0;
}
