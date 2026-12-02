using Contacts.Dtos.People;
using Contacts.Dtos.Enums;

namespace Contacts.ServiceContracts;

public interface IPeopleService
{
    Task<PersonResponse?> GetPersonById(Guid? id);

    Task<List<PersonResponse>?> GetAllPeople();

    Task<List<PersonResponse>?> GetFilteredPeople(PersonFields? filterField, string? filterTerm);

    Task<List<PersonResponse>?> SortPeople(List<PersonResponse>? people, PersonFields? sortField, SortOrder? sortOrder);

    Task<PersonResponse?> AddPerson(PersonAddRequest? request);

    Task<PersonResponse?> EditPerson(PersonEditRequest? request);

    Task<bool> DeletePerson(Guid? id);
}
