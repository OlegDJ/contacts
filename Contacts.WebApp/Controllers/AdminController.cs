using Microsoft.AspNetCore.Mvc;
using Contacts.ServiceContracts;
using Contacts.Dtos.Countries;
using Contacts.WebApp.ViewModels.Admin;

namespace Contacts.WebApp.Controllers;

[Route("[controller]")]
public class AdminController(
    IPeopleService peopleService,
    ICountriesService countriesService
) : Controller
{
    private readonly IPeopleService _peopleService = peopleService;

    private readonly ICountriesService _countriesService = countriesService;

    public async Task<IActionResult> Index()
    {
        IndexViewModel viewModel = new(await _countriesService.GetAllCountries());

        return View(viewModel);
    }

    [HttpGet("add-country")]
    public async Task<IActionResult> AddCountry()
    {
        CountryAddRequest request = new() { Name = string.Empty };

        return View(request);
    }

    [HttpPost("add-country")]
    public async Task<IActionResult> AddCountry([FromForm] CountryAddRequest request)
    {
        if (!ModelState.IsValid)
        {
            var errorMessages = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage);
            return BadRequest("Cancelled.\n" + string.Join('\n', errorMessages));
        }

        CountryResponse? response = await _countriesService.AddCountry(request);
        if (response == null)
            return BadRequest("Failed.\nServer responded with null.");

        return RedirectToAction(nameof(Index));
    }

    [HttpGet("edit-country")]
    public async Task<IActionResult> EditCountry(Guid id)
    {
        CountryResponse? response = await _countriesService.GetCountryById(id);
        if (response == null)
            return BadRequest("Cancelled.\nNo entry with given ID.");

        CountryEditRequest request = new()
        {
            Id = response.Id,
            Name = response.Name,
            PhoneCode = response.PhoneCode
        };

        return View(request);
    }

    [HttpPost("edit-country")]
    public async Task<IActionResult> EditCountry([FromForm] CountryEditRequest request)
    {
        if (!ModelState.IsValid)
        {
            var errorMessages = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage);
            return BadRequest("Cancelled.\n" + string.Join('\n', errorMessages));
        }

        CountryResponse? response = await _countriesService.EditCountry(request);
        if (response == null)
            return BadRequest("Failed.\nServer responded with null.");

        return RedirectToAction(nameof(Index));
    }

    [HttpGet("delete-country")]
    public async Task<IActionResult> DeleteCountry(Guid id)
    {
        CountryResponse? response = await _countriesService.GetCountryById(id);
        if (response == null)
            return BadRequest("Cancelled.\nNo entry with given ID.");

        return View(response);
    }

    [HttpPost("delete-country")]
    [ActionName(nameof(DeleteCountry))]
    public async Task<IActionResult> DeleteCountryPost(Guid id)
    {
        bool isDeleted = await _countriesService.DeleteCountry(id);

        if (!isDeleted)
            return BadRequest("Failed.\nCould not delete entry.");

        await _peopleService.ClearCountryReferences(id);

        return RedirectToAction(nameof(Index));
    }
}
