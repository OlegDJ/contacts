using Contacts.Dtos.Countries;

namespace Contacts.WebApp.ViewModels.Admin;

public record IndexViewModel(
    List<CountryResponse> Countries
);
