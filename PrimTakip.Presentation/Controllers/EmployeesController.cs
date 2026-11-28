using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using PrimTakip.Application.DTOs.Employees;
using PrimTakip.Application.Exceptions;
using PrimTakip.Application.Services.Employees;
using PrimTakip.Domain.Enums;
using PrimTakip.Presentation.Models;

namespace PrimTakip.Presentation.Controllers;

public class EmployeesController(IEmployeeService employees) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(
        string? search, Department? department, CancellationToken cancellationToken,
        int pageNumber = 1, int pageSize = PaginationViewModel.DefaultPageSize)
    {
        if (!ModelState.IsValid)
            return BadRequest("Geçerli bir bölüm seçin.");

        var query = search?.Trim() ?? string.Empty;
        var page = await employees.GetPageAsync(query, department, pageNumber,
            PaginationViewModel.NormalizePageSize(pageSize), cancellationToken);
        var totalCount = query.Length == 0 && department is null
            ? page.TotalCount
            : await employees.CountAsync(cancellationToken);

        return View(new EmployeeIndexViewModel(page.Select(ToListItem), totalCount, query, department));
    }

    [HttpGet]
    public async Task<IActionResult> CheckRegistrationNumber(
        string? registrationNumber, int? employeeId, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return BadRequest();

        try
        {
            return Json(await employees.IsRegistrationNumberAvailableAsync(registrationNumber, employeeId, cancellationToken));
        }
        catch (ValidationException exception)
        {
            return Json(exception.Message);
        }
    }

    [HttpGet]
    public IActionResult Create() => View(new EmployeeFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Create(EmployeeFormViewModel form, CancellationToken cancellationToken) =>
        SaveAsync(null, form, cancellationToken);

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        try
        {
            var employee = await employees.GetByIdAsync(id, cancellationToken);
            ViewData["EmployeeId"] = id;

            return View(new EmployeeFormViewModel
            {
                EmployeeId = id,
                RegistrationNumber = employee.RegistrationNumber,
                FullName = employee.FullName,
                Department = employee.Department,
                HireDate = employee.HireDate
            });
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Edit(int id, EmployeeFormViewModel form, CancellationToken cancellationToken) =>
        SaveAsync(id, form, cancellationToken);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(
        int id, string? search, Department? department, CancellationToken cancellationToken,
        int pageNumber = 1, int pageSize = PaginationViewModel.DefaultPageSize)
    {
        if (!ModelState.IsValid)
            return BadRequest();

        try
        {
            await employees.DeleteAsync(id, cancellationToken);
        }
        catch (NotFoundException)
        {
            return NotFound();
        }

        TempData["EmployeeMessage"] = "Personel silindi.";
        return RedirectToAction(nameof(Index), new { search, department = (int?)department, pageNumber, pageSize = PaginationViewModel.NormalizePageSize(pageSize) });
    }

    [HttpGet]
    public async Task<IActionResult> Trash(CancellationToken cancellationToken)
    {
        var records = await employees.ListDeletedAsync(cancellationToken);
        return View(records.Select(ToListItem).ToList());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Restore(int id, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return BadRequest();

        try
        {
            await employees.RestoreAsync(id, cancellationToken);
        }
        catch (NotFoundException)
        {
            return NotFound();
        }

        TempData["EmployeeMessage"] = "Personel geri yüklendi.";
        return RedirectToAction(nameof(Trash));
    }

    private static EmployeeListItem ToListItem(EmployeeDto employee) =>
        new(employee.Id, employee.RegistrationNumber, employee.FullName, employee.Department, employee.HireDate);

    private async Task<IActionResult> SaveAsync(
        int? id, EmployeeFormViewModel form, CancellationToken cancellationToken)
    {
        ViewData["EmployeeId"] = id;
        form.EmployeeId = id;
        var view = id is null ? nameof(Create) : nameof(Edit);

        if (!ModelState.IsValid)
            return View(view, form);

        var department = form.Department.GetValueOrDefault();

        try
        {
            if (id is int employeeId)
            {
                await employees.UpdateAsync(employeeId,
                    new(form.RegistrationNumber, form.FullName, department, form.HireDate), cancellationToken);
            }
            else
            {
                await employees.CreateAsync(
                    new(form.RegistrationNumber, form.FullName, department, form.HireDate), cancellationToken);
            }
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
        catch (ConflictException exception)
        {
            ModelState.AddModelError(nameof(form.RegistrationNumber), exception.Message);
            return View(view, form);
        }
        catch (Exception exception) when (exception is ValidationException or ConcurrentWriteException)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return View(view, form);
        }

        TempData["EmployeeMessage"] = id is null ? "Personel eklendi." : "Personel bilgileri güncellendi.";
        return RedirectToAction(nameof(Index));
    }
}
