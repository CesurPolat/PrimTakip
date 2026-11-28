using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PrimTakip.Application.DTOs.Productions;
using PrimTakip.Application.Exceptions;
using PrimTakip.Application.Services.Employees;
using PrimTakip.Application.Services.Productions;
using PrimTakip.Domain.Enums;
using PrimTakip.Domain.Exceptions;
using PrimTakip.Presentation.Models;

namespace PrimTakip.Presentation.Controllers;

public class ProductionsController(IProductionService production, IEmployeeService employees) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(
        string? search, DateOnly? date, ShiftType? shift, CancellationToken cancellationToken,
        int pageNumber = 1, int pageSize = PaginationViewModel.DefaultPageSize)
    {
        if (!ModelState.IsValid)
            return BadRequest("Tarih veya vardiya filtresi geçersiz.");

        var query = search?.Trim() ?? string.Empty;
        var page = await production.GetPageAsync(query, date, shift, pageNumber,
            PaginationViewModel.NormalizePageSize(pageSize), cancellationToken);

        return View(new ProductionIndexViewModel(page, query, date, shift));
    }

    [HttpGet]
    public Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        var form = new ProductionFormViewModel
        {
            Date = DateOnly.FromDateTime(DateTime.Today),
            DefectiveQuantity = 0
        };

        return RenderFormAsync(nameof(Create), form, null, cancellationToken);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Create(ProductionFormViewModel form, CancellationToken cancellationToken) =>
        SaveAsync(null, form, cancellationToken);

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        try
        {
            var record = await production.GetByIdAsync(id, cancellationToken);
            var form = new ProductionFormViewModel
            {
                EmployeeId = record.EmployeeId,
                Date = record.Date,
                Shift = record.Shift,
                ProducedQuantity = record.ProducedQuantity,
                DefectiveQuantity = record.DefectiveQuantity
            };

            return await RenderFormAsync(nameof(Edit), form, record, cancellationToken);
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Edit(int id, ProductionFormViewModel form, CancellationToken cancellationToken) =>
        SaveAsync(id, form, cancellationToken);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(
        int id, string? search, DateOnly? date, ShiftType? shift, CancellationToken cancellationToken,
        int pageNumber = 1, int pageSize = PaginationViewModel.DefaultPageSize)
    {
        if (!ModelState.IsValid)
            return BadRequest();

        try
        {
            await production.DeleteAsync(id, cancellationToken);
        }
        catch (NotFoundException)
        {
            return NotFound();
        }

        TempData["ProductionMessage"] = "Üretim kaydı silindi.";
        return RedirectToAction(nameof(Index),
            new { search, date = date?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), shift = (int?)shift, pageNumber, pageSize = PaginationViewModel.NormalizePageSize(pageSize) });
    }

    [HttpGet]
    public async Task<IActionResult> Trash(CancellationToken cancellationToken) =>
        View(await production.ListDeletedAsync(cancellationToken));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Restore(int id, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return BadRequest();

        try
        {
            await production.RestoreAsync(id, cancellationToken);
            TempData["ProductionMessage"] = "Üretim kaydı geri yüklendi.";
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
        catch (DomainException exception)
        {
            TempData["ProductionError"] = exception.Message;
        }
        catch (ConflictException exception)
        {
            TempData["ProductionError"] = exception.Message;
        }

        return RedirectToAction(nameof(Trash));
    }

    private async Task<IActionResult> SaveAsync(
        int? id, ProductionFormViewModel form, CancellationToken cancellationToken)
    {
        if (ModelState.IsValid)
        {
            try
            {
                var request = new SaveProductionRecordDto(
                    form.EmployeeId!.Value,
                    form.Date!.Value,
                    form.Shift!.Value,
                    form.ProducedQuantity!.Value,
                    form.DefectiveQuantity!.Value);

                if (id is int recordId)
                    await production.UpdateAsync(recordId, request, cancellationToken);
                else
                    await production.CreateAsync(request, cancellationToken);

                TempData["ProductionMessage"] = id is null ? "Üretim kaydı eklendi." : "Üretim kaydı güncellendi.";
                return RedirectToAction(nameof(Index));
            }
            catch (NotFoundException)
            {
                return NotFound();
            }
            catch (DomainException exception)
            {
                ModelState.AddModelError(string.Empty, exception.Message);
            }
            catch (ConflictException exception)
            {
                ModelState.AddModelError(string.Empty, exception.Message);
            }
        }

        if (id is null)
            return await RenderFormAsync(nameof(Create), form, null, cancellationToken);

        try
        {
            var original = await production.GetByIdAsync(id.Value, cancellationToken);
            return await RenderFormAsync(nameof(Edit), form, original, cancellationToken);
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }

    private async Task<IActionResult> RenderFormAsync(
        string view, ProductionFormViewModel form, ProductionRecordDto? original, CancellationToken cancellationToken)
    {
        var activeEmployees = await employees.ListAsync(cancellationToken: cancellationToken);
        form.Employees = activeEmployees.Select(employee => new SelectListItem(
            $"{employee.FullName} ({employee.RegistrationNumber})",
            employee.Id.ToString(CultureInfo.InvariantCulture))).ToList();

        if (original is not null && activeEmployees.All(employee => employee.Id != original.EmployeeId))
        {
            form.Employees.Add(new SelectListItem(
                $"{original.EmployeeFullName} ({original.EmployeeRegistrationNumber}) – arşivde",
                original.EmployeeId.ToString(CultureInfo.InvariantCulture)));
        }

        ViewData["ProductionId"] = original?.Id;
        return View(view, form);
    }
}
