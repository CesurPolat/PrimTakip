using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using PrimTakip.Application.Exceptions;
using PrimTakip.Application.Services.Employees;
using PrimTakip.Domain.Enums;
using PrimTakip.Presentation.Models;

namespace PrimTakip.Presentation.Controllers;

public class EmployeesController(IEmployeeService employees) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? search, Department? department, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return BadRequest("Geçerli bir bölüm seçin.");

        var query = search?.Trim() ?? string.Empty;
        var records = await employees.ListAsync(query, department, cancellationToken);
        var totalCount = query.Length == 0 && department is null
            ? records.Count
            : await employees.CountAsync(cancellationToken);

        var items = records.Select(employee => new EmployeeListItem(
            employee.Id, employee.RegistrationNumber, employee.FullName,
            employee.Department, employee.HireDate)).ToList();

        return View(new EmployeeIndexViewModel(items, totalCount, query, department));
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

    private async Task<IActionResult> SaveAsync(
        int? id, EmployeeFormViewModel form, CancellationToken cancellationToken)
    {
        ViewData["EmployeeId"] = id;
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
        catch (ValidationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return View(view, form);
        }

        TempData["EmployeeMessage"] = id is null ? "Personel eklendi." : "Personel bilgileri güncellendi.";
        return RedirectToAction(nameof(Index));
    }
}
