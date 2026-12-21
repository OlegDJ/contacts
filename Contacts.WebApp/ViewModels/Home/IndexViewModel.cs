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

    public required PersonField CurFilterField { get; init; }
    public required string? CurFilterTerm { get; init; }

    public required PersonField CurSortField { get; init; }
    public required SortOrder CurSortOrder { get; init; }
}
