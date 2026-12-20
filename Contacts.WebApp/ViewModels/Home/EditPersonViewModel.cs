using Contacts.Dtos.People;

namespace Contacts.WebApp.ViewModels.Home;

public record EditPersonViewModel : HomeViewModel
{
    public PersonEditRequest Request { get; init; } = new();
}
