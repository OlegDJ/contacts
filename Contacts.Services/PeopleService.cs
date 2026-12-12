using Contacts.ServiceContracts;
using Contacts.Entities;
using Contacts.Dtos.People;
using Contacts.Dtos.Enums;
using Contacts.Dtos.Validation;
using Contacts.Services.Extensions;

namespace Contacts.Services;

public class PeopleService(ICountriesService countriesService) : IPeopleService
{
    private readonly List<Person> _people = [];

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
        throw new NotImplementedException();
    }

    public async Task<List<PersonResponse>> SortPeople(
        List<PersonResponse> people,
        PersonField sortField,
        SortOrder sortOrder
    )
    {
        throw new NotImplementedException();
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
