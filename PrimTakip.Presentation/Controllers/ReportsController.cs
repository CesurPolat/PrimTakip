using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using PrimTakip.Application.DTOs.Reports;
using PrimTakip.Application.Exceptions;
using PrimTakip.Application.Pagination;
using PrimTakip.Application.Services.Reports;
using PrimTakip.Domain.Enums;
using PrimTakip.Presentation.Models;

namespace PrimTakip.Presentation.Controllers;

public class ReportsController(IBonusReportService reports) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(
        string? month, Department? department, CancellationToken cancellationToken,
        int pageNumber = 1, int pageSize = PaginationViewModel.DefaultPageSize)
    {
        if (!ModelState.IsValid || !TryGetMonth(month, out var selectedMonth))
            return BadRequest("Ay veya bölüm filtresi geçersiz.");

        var report = await reports.GetMonthlyReportAsync(selectedMonth, department, cancellationToken);
        var page = PagedResult<EmployeeBonusSummaryDto>.FromList(
            report.Employees, pageNumber, PaginationViewModel.NormalizePageSize(pageSize));
        var totalPayable = report.Employees.Sum(employee => employee.Result.FinalBonus);

        return View(new MonthlyBonusReportViewModel(report.Month, report.Department, page, totalPayable));
    }

    [HttpGet]
    public async Task<IActionResult> EmployeeDetail(
        int id, string? month, Department? department, CancellationToken cancellationToken,
        int pageNumber = 1, int pageSize = PaginationViewModel.DefaultPageSize)
    {
        if (!ModelState.IsValid || !TryGetMonth(month, out var selectedMonth))
            return BadRequest("Ay veya bölüm filtresi geçersiz.");

        try
        {
            var detail = await reports.GetEmployeeDetailAsync(id, selectedMonth, cancellationToken);
            ViewData["Department"] = (int?)department;
            ViewData["PageNumber"] = pageNumber > 1 ? pageNumber : null;
            ViewData["PageSize"] = PaginationViewModel.NormalizePageSize(pageSize);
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
