using Microsoft.AspNetCore.Mvc;
using Contacts.ServiceContracts;
using Contacts.Dtos.People;
using Contacts.Dtos.Countries;
using Contacts.Dtos.Enums;
using Contacts.WebApp.ViewModels.Home;

namespace Contacts.WebApp.Controllers;

[Route("[controller]")]
public class HomeController(
    IPeopleService peopleService,
    ICountriesService countriesService
) : Controller
{
    private readonly IPeopleService _peopleService = peopleService;
    private readonly ICountriesService _countriesService = countriesService;

    public async Task<IActionResult> Index(
        PersonField filterField = PersonField.Name,
        string filterTerm = "",
        PersonField sortField = PersonField.Name,
        SortOrder sortOrder = SortOrder.Asc
    )
    {
        List<PersonResponse> people;

        if (!string.IsNullOrEmpty(filterTerm))
            people = await _peopleService.GetFilteredPeople(filterField, filterTerm);
        else
            people = await _peopleService.GetAllPeople();

        people = await _peopleService.SortPeople(people, sortField, sortOrder);

        List<CountryResponse> countries = await _countriesService.GetAllCountries();

        IndexViewModel viewModel = new()
        {
            DisplayPeople = people,
            CurFilterField = filterField,
            CurFilterTerm = filterTerm,
            CurSortField = sortField,
            CurSortOrder = sortOrder,
            Countries = countries
        };

        return View(viewModel);
    }
}
