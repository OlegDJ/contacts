using Contacts.Dtos.People;
using Contacts.Dtos.Countries;

namespace Contacts.WebApp.ViewModels.Home;

/// <param name="Person">
/// Response carrying the person's display-only information.
/// </param>
/// <param name="Country">
/// Country entry connected to the person, carrying information to display.
/// </param>
public record DeletePersonViewModel(
    PersonResponse Person,
    CountryResponse? Country
);
