using Contacts.Dtos.People;
using Contacts.Dtos.Countries;
using Contacts.Dtos.Enums;

namespace Contacts.WebApp.ViewModels.Home;

/// <param name="People">
/// List of filtered and sorted people, ready to be displayed.
/// </param>
public record IndexViewModel(
    List<PersonResponse> People,
    List<CountryResponse> Countries,
    PersonField CurFilterField,
    string? CurFilterTerm,
    PersonField CurSortField,
    SortOrder CurSortOrder
);
