using Contacts.Dtos.People;
using Contacts.Dtos.Countries;
using Contacts.Dtos.Enums;

namespace Contacts.WebApp.ViewModels.Home;

public class AddPersonViewModel
{
    public PersonAddRequest Request { get; init; } = new();

    public Dictionary<Gender, string> DisplayGenders { get; init; } = new()
    {
        { Gender.Male, "Male" },
        { Gender.Female, "Female" },
        { Gender.NonBinary, "Non-Binary" },
        { Gender.Other, "Other" }
    };

    public List<CountryResponse>? Countries { get; init; }
}
