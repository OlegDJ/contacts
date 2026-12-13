using Contacts.Dtos.Countries;
using Contacts.Dtos.People;

namespace Contacts.WebApp.ViewModels.Home;

public class DeletePersonViewModel
{
    public PersonResponse? Response { get; init; }

    public string? DisplayGender { get; init; }

    public CountryResponse? Country { get; init; }
}
