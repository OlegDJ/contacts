using Microsoft.AspNetCore.Mvc;
using Contacts.ServiceContracts;

namespace Contacts.WebApp.Controllers;

[Route("[controller]")]
public class HomeController(IPeopleService peopleService) : Controller
{
    private readonly IPeopleService _peopleService = peopleService;

    public async Task<IActionResult> Index()
    {
        return View();
    }
}
