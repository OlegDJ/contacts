using Contacts.Dtos.People;

namespace Contacts.WebApp.ViewModels.Home;

public record AddPersonViewModel : HomeViewModel
{
    public PersonAddRequest Request { get; init; } = new();
}
