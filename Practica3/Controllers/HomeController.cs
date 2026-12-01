using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Practica3.Models;

namespace Practica3.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult StatusCode(int code)
        {
            if (code == 404)
                return View("NotFound");

            return View("Error");
        }
    }
}
