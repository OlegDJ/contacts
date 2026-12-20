using Contacts.Dtos.Countries;
using Contacts.Dtos.Enums;

namespace Contacts.WebApp.ViewModels.Home;

/// <summary>
/// Abstract view model containing shared data for all views.
/// </summary>
public abstract record HomeViewModel
{
    public Dictionary<Gender, string> DisplayGenders { get; } = new()
    {
        { Gender.Male, "Male" },
        { Gender.Female, "Female" },
        { Gender.NonBinary, "Non-Binary" },
        { Gender.Other, "Other" }
    };

    public List<CountryResponse> Countries { get; init; } = [];
}
