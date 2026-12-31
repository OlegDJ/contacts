using Contacts.Dtos.People;
using Contacts.Dtos.Enums;

namespace Contacts.ServiceContracts;

public interface IPeopleService
{
    Task<PersonResponse?> GetPersonById(Guid id);

    /// <returns>
    /// Filtered and sorted list of PersonResponse.
    /// If no arguments given, all people sorted by name.
    /// </returns>
    Task<List<PersonResponse>> GetPeople(
        PersonField filterField = PersonField.Name,
        string? filterTerm = null,
        PersonField sortField = PersonField.Name,
        SortOrder sortOrder = SortOrder.Asc
    );

    /// <returns>Added person in PersonResponse if succeeded; otherwise, null.</returns>
    Task<PersonResponse?> AddPerson(PersonAddRequest request);

    /// <returns>Edited person in PersonResponse if succeeded; otherwise, null.</returns>
    Task<PersonResponse?> EditPerson(PersonEditRequest request);

    /// <returns>True if the person was deleted; false if not found.</returns>
    Task<bool> DeletePerson(Guid id);

    Task ResetMockData();
}
