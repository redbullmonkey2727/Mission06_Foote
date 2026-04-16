using Microsoft.AspNetCore.Mvc;

namespace Mission06_Foote.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult GetToKnowJoel()
    {
        return View();
    }
}
