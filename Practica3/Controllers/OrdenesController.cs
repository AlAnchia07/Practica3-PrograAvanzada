using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Practica3.Controllers;

[Authorize(Policy = "TechRepairManagement")]
public class OrdenesController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }
}
