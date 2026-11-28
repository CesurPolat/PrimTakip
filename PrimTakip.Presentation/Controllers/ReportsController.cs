using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using PrimTakip.Application.Exceptions;
using PrimTakip.Application.Services.Reports;
using PrimTakip.Domain.Enums;

namespace PrimTakip.Presentation.Controllers;

public class ReportsController(IBonusReportService reports) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(
        string? month, Department? department, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid || !TryGetMonth(month, out var selectedMonth))
            return BadRequest("Ay veya bölüm filtresi geçersiz.");

        return View(await reports.GetMonthlyReportAsync(selectedMonth, department, cancellationToken));
    }

    [HttpGet]
    public async Task<IActionResult> EmployeeDetail(
        int id, string? month, Department? department, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid || !TryGetMonth(month, out var selectedMonth))
            return BadRequest("Ay veya bölüm filtresi geçersiz.");

        try
        {
            var detail = await reports.GetEmployeeDetailAsync(id, selectedMonth, cancellationToken);
            ViewData["Department"] = department;
            return View(detail);
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }

    private static bool TryGetMonth(string? value, out DateOnly month)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            return DateOnly.TryParseExact(value + "-01", "yyyy-MM-dd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out month);
        }

        var today = DateTime.Today;
        month = new DateOnly(today.Year, today.Month, 1);
        return true;
    }
}
