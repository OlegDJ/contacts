using Contacts.Dtos.People;
using Contacts.Dtos.Enums;

namespace Contacts.ServiceContracts;

public interface IPeopleService
{
    Task<PersonResponse?> GetPersonById(Guid? id);

    Task<List<PersonResponse>?> GetAllPeople();

    /// <param name="filterField">
    /// Person field to filter by. If null, no filtering is applied.
    /// </param>
    /// <param name="filterTerm">
    /// Term used to filter with. If null or empty, no filtering is applied.
    /// </param>
    /// <returns>List of matching people; if no filtering applied, list of all people.</returns>
    Task<List<PersonResponse>?> GetFilteredPeople(PersonFields? filterField, string? filterTerm);

    /// <param name="people">
    /// List of PersonResponse to sort. Original instance is not modified.
    /// </param>
    /// <param name="sortField">
    /// Person field to sort by. If null, order is kept as is.
    /// </param>
    /// <param name="sortOrder">Direction of sorting. If null, ascending is used.</param>
    /// <returns>
    /// New, sorted list of PersonResponse if given sortField; otherwise, original list.
    /// </returns>
    Task<List<PersonResponse>?> SortPeople(List<PersonResponse>? people, PersonFields? sortField, SortOrder? sortOrder);

    Task<PersonResponse?> AddPerson(PersonAddRequest? request);

    Task<PersonResponse?> EditPerson(PersonEditRequest? request);

    /// <returns>True if the person was deleted; false if not found.</returns>
    Task<bool> DeletePerson(Guid? id);
}
