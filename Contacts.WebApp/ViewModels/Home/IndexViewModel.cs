using Contacts.Dtos.People;
using Contacts.Dtos.Countries;
using Contacts.Dtos.Enums;

namespace Contacts.WebApp.ViewModels.Home;

public record IndexViewModel
{
    public Dictionary<PersonField, string> DisplayPersonFields { get; init; } = new()
    {
        { PersonField.Name, "Name" },
        { PersonField.Surname, "Surname" },
        { PersonField.Gender, "Gender" },
        { PersonField.BirthDate, "Date of Birth" },
        { PersonField.EmailAddress, "Email Address" },
        { PersonField.PhoneNumber, "Phone Number" },
        { PersonField.HomeAddress, "Home Address" },
        { PersonField.Country, "Country" },
        { PersonField.Note, "Note" }
    };

    public PersonField CurFilterField { get; init; } = PersonField.Name;
    public string? CurFilterTerm { get; init; }

    public PersonField CurSortField { get; init; } = PersonField.Name;
    public SortOrder CurSortOrder { get; init; } = SortOrder.Asc;

    /// <summary>
    /// List of filtered and sorted people, ready to be displayed.
    /// </summary>
    public List<PersonResponse>? DisplayPeople { get; init; }

    public Dictionary<Gender, string> DisplayGenders { get; init; } = new()
    {
        { Gender.Male, "Male" },
        { Gender.Female, "Female" },
        { Gender.NonBinary, "Non-Binary" },
        { Gender.Other, "Other" }
    };

    public List<CountryResponse>? Countries { get; init; }
}
