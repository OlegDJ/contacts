using Microsoft.AspNetCore.Mvc;
using Contacts.ServiceContracts;
using Contacts.Dtos.People;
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

        IndexViewModel viewModel = new()
        {
            DisplayPeople = await _peopleService.SortPeople(people, sortField, sortOrder),
            CurFilterField = filterField,
            CurFilterTerm = filterTerm,
            CurSortField = sortField,
            CurSortOrder = sortOrder,
            Countries = await _countriesService.GetAllCountries()
        };

        return View(viewModel);
    }

    [HttpGet("add-person")]
    public async Task<IActionResult> AddPerson()
    {
        AddPersonViewModel viewModel = new()
        {
            Countries = await _countriesService.GetAllCountries()
        };
        return View(viewModel);
    }

    [HttpPost("add-person")]
    public async Task<IActionResult> AddPerson([FromForm] PersonAddRequest request)
    {
        if (!ModelState.IsValid)
        {
            var errorMessages = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage);
            return BadRequest("Cancelled.\n" + string.Join('\n', errorMessages));
        }

        PersonResponse? response = await _peopleService.AddPerson(request);
        if (response == null)
            return BadRequest("Failed.\nServer responded with null.");

        return RedirectToAction(nameof(Index));
    }
}
