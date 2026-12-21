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
            Request = new() { Name = string.Empty },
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

    [HttpGet("edit-person")]
    public async Task<IActionResult> EditPerson(Guid id)
    {
        PersonResponse? response = await _peopleService.GetPersonById(id);
        if (response == null)
            return BadRequest("Cancelled.\nNo entry with given ID.");

        PersonEditRequest request = new()
        {
            Id = response.Id,
            Name = response.Name,
            Surname = response.Surname,
            Gender = response.Gender,
            BirthDate = response.BirthDate,
            EmailAddress = response.EmailAddress,
            PhoneNumber = response.PhoneNumber,
            HomeAddress = response.HomeAddress,
            CountryId = response.CountryId,
            Note = response.Note
        };

        EditPersonViewModel viewModel = new()
        {
            Request = request,
            Countries = await _countriesService.GetAllCountries()
        };
        return View(viewModel);
    }

    [HttpPost("edit-person")]
    public async Task<IActionResult> EditPerson([FromForm] PersonEditRequest request)
    {
        if (!ModelState.IsValid)
        {
            var errorMessages = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage);
            return BadRequest("Cancelled.\n" + string.Join('\n', errorMessages));
        }

        PersonResponse? response = await _peopleService.EditPerson(request);
        if (response == null)
            return BadRequest("Failed.\nServer responded with null.");

        return RedirectToAction(nameof(Index));
    }
}
