using Contacts.Dtos.People;
using Contacts.Dtos.Enums;

namespace Contacts.WebApp.ViewModels.Home;

public record IndexViewModel : HomeViewModel
{
    /// <summary>
    /// List of filtered and sorted people, ready to be displayed.
    /// </summary>
    public List<PersonResponse> DisplayPeople { get; init; } = [];

    public Dictionary<PersonField, string> DisplayPersonFields { get; } = new()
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

    public PersonField CurFilterField { get; init; }
    public string? CurFilterTerm { get; init; }

    public PersonField CurSortField { get; init; }
    public SortOrder CurSortOrder { get; init; }
}
