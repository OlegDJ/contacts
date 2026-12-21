using Contacts.Dtos.People;
using Contacts.Dtos.Countries;

namespace Contacts.WebApp.ViewModels.Home;

public record AddPersonViewModel(
    PersonAddRequest Request,
    List<CountryResponse> Countries
);
