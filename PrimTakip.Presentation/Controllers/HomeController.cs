using Microsoft.AspNetCore.Mvc;
using PrimTakip.Presentation.Models;
using PrimTakip.Application.Services.Employees;
using System.Diagnostics;

namespace PrimTakip.Presentation.Controllers
{
    public class HomeController : Controller
    {
        private readonly IEmployeeService _employees;

        public HomeController(IEmployeeService employees)
        {
            _employees = employees;
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            return View(await _employees.CountAsync(cancellationToken));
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
