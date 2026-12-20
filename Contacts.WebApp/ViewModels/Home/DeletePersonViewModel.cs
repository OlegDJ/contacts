using Contacts.Dtos.People;

namespace Contacts.WebApp.ViewModels.Home;

public record DeletePersonViewModel : HomeViewModel
{
    public PersonResponse? Response { get; init; }
}
