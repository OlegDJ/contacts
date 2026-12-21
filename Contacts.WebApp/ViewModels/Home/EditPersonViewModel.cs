using Contacts.Dtos.People;

namespace Contacts.WebApp.ViewModels.Home;

public record EditPersonViewModel : HomeViewModel
{
    public required PersonEditRequest Request { get; init; }
}
