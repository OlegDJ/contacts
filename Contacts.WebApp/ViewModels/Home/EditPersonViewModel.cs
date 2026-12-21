using Contacts.Dtos.People;
using Contacts.Dtos.Countries;

namespace Contacts.WebApp.ViewModels.Home;

public record EditPersonViewModel(
    PersonEditRequest Request,
    List<CountryResponse> Countries
);
