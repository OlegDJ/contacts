using Contacts.Dtos.People;

namespace Contacts.WebApp.ViewModels.Home;

public record DeletePersonViewModel : HomeViewModel
{
    public required PersonResponse Response { get; init; }
}
