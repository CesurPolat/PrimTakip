using Microsoft.AspNetCore.Mvc;
using PrimTakip.Presentation.Models;
using PrimTakip.Presentation.Services;
using System.Diagnostics;

namespace PrimTakip.Presentation.Controllers
{
    public class HomeController : Controller
    {
        private readonly DemoEmployeeDirectory _employees;

        public HomeController(DemoEmployeeDirectory employees)
        {
            _employees = employees;
        }

        public IActionResult Index()
        {
            return View(_employees.GetAll());
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
