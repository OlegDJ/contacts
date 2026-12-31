using Contacts.Dtos.Enums;

namespace Contacts.Dtos.Formatting;

public static class FormattedEnums
{
    public static readonly IReadOnlyDictionary<PersonField, string> PersonFields =
        new Dictionary<PersonField, string>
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

    public static readonly IReadOnlyDictionary<Gender, string> Genders =
        new Dictionary<Gender, string>
        {
            { Gender.Male, "Male" },
            { Gender.Female, "Female" },
            { Gender.NonBinary, "Non-Binary" },
            { Gender.Other, "Other" }
        };

    public static readonly IReadOnlyDictionary<Gender, string?> Pronouns =
        new Dictionary<Gender, string?>
        {
            { Gender.Male, "He/Him" },
            { Gender.Female, "She/Her" },
            { Gender.NonBinary, "They/Them" },
            { Gender.Other, null }
        };

    public static readonly IReadOnlyDictionary<SortOrder, string> SortOrders =
        new Dictionary<SortOrder, string>
        {
            { SortOrder.Asc, "Asc." },
            { SortOrder.Desc, "Desc." }
        };
}
