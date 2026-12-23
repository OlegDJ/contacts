using Contacts.Dtos.People;
using Contacts.Dtos.Enums;

namespace Contacts.ServiceContracts;

public interface IPeopleService
{
    Task<PersonResponse?> GetPersonById(Guid id);

    Task<List<PersonResponse>> GetAllPeople();

    /// <returns>
    /// Filtered list of PersonResponse if succeeded; otherwise, empty list.
    /// </returns>
    Task<List<PersonResponse>> GetFilteredPeople(
        PersonField filterField,
        string filterTerm
    );

    /// <param name="people">
    /// List of PersonResponse to sort. This original instance is not modified.
    /// </param>
    /// <returns>
    /// New, sorted list of PersonResponse if succeeded; otherwise, empty list.
    /// </returns>
    Task<List<PersonResponse>> SortPeople(
        List<PersonResponse> people,
        PersonField sortField,
        SortOrder sortOrder
    );

    /// <returns>Added person in PersonResponse if succeeded; otherwise, null.</returns>
    Task<PersonResponse?> AddPerson(PersonAddRequest request);

    /// <returns>Edited person in PersonResponse if succeeded; otherwise, null.</returns>
    Task<PersonResponse?> EditPerson(PersonEditRequest request);

    /// <returns>True if the person was deleted; false if not found.</returns>
    Task<bool> DeletePerson(Guid id);

    /// <summary>Removes country ID from all people who reference it.</summary>
    Task ClearCountryReferences(Guid countryId);
}
