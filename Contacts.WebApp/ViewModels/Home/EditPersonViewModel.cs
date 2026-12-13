using Contacts.Dtos.Countries;
using Contacts.Dtos.Enums;
using Contacts.Dtos.People;

namespace Contacts.WebApp.ViewModels.Home;

public class EditPersonViewModel
{
    public PersonEditRequest Request { get; init; } = new();

    public Dictionary<Gender, string> DisplayGenders { get; init; } = new()
    {
        { Gender.Male, "Male" },
        { Gender.Female, "Female" },
        { Gender.NonBinary, "Non-Binary" },
        { Gender.Other, "Other" }
    };

    public List<CountryResponse>? Countries { get; init; }
}
