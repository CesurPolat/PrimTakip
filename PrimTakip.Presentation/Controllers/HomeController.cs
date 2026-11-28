using Microsoft.AspNetCore.Mvc;
using PrimTakip.Presentation.Models;
using PrimTakip.Application.Services.Dashboard;
using System.Diagnostics;

namespace PrimTakip.Presentation.Controllers
{
    public class HomeController(IDashboardService dashboard) : Controller
    {
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            return View(await dashboard.GetSummaryAsync(today, cancellationToken));
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
