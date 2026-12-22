using Microsoft.AspNetCore.Mvc;
using Contacts.ServiceContracts;
using Contacts.Dtos.Countries;
using Contacts.WebApp.ViewModels.Admin;

namespace Contacts.WebApp.Controllers;

[Route("[controller]")]
public class AdminController(ICountriesService countriesService) : Controller
{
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
}
