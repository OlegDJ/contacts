using Contacts.Dtos.People;

namespace Contacts.WebApp.ViewModels.Home;

public record AddPersonViewModel : HomeViewModel
{
    public required PersonAddRequest Request { get; init; }
}
