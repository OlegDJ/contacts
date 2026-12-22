using Microsoft.AspNetCore.Mvc;
using Contacts.ServiceContracts;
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
}
