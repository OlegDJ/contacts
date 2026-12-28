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
        string? filterTerm = "",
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

        IndexViewModel viewModel = new(
            people,
            countries,
            filterField,
            filterTerm,
            sortField,
            sortOrder
        );
        return View(viewModel);
    }

    [HttpGet("add-person")]
    public async Task<IActionResult> AddPerson()
    {
        PersonAddRequest request = new() { Name = string.Empty };

        List<CountryResponse> countries = await _countriesService.GetAllCountries();

        AddPersonViewModel viewModel = new(request, countries);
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

        List<CountryResponse> countries = await _countriesService.GetAllCountries();

        EditPersonViewModel viewModel = new(request, countries);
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

    [HttpGet("delete-person")]
    public async Task<IActionResult> DeletePerson(Guid id)
    {
        PersonResponse? response = await _peopleService.GetPersonById(id);
        if (response == null)
            return BadRequest("Cancelled.\nNo entry with given ID.");

        CountryResponse? country = null;
        if (response.CountryId != null)
            country = await _countriesService.GetCountryById(response.CountryId.Value);

        DeletePersonViewModel viewModel = new(response, country);
        return View(viewModel);
    }

    [HttpPost("delete-person")]
    [ActionName(nameof(DeletePerson))]
    public async Task<IActionResult> DeletePersonPost(Guid id)
    {
        bool isDeleted = await _peopleService.DeletePerson(id);

        if (!isDeleted)
            return BadRequest("Failed.\nCould not delete entry.");

        return RedirectToAction(nameof(Index));
    }
}
