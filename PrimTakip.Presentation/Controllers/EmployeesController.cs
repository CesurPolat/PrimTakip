using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using PrimTakip.Domain.Enums;
using PrimTakip.Presentation.Models;
using PrimTakip.Presentation.Services;

namespace PrimTakip.Presentation.Controllers;

public class EmployeesController(DemoEmployeeDirectory employees) : Controller
{
    private static readonly CompareInfo SearchComparer = CultureInfo.GetCultureInfo("tr-TR").CompareInfo;

    [HttpGet]
    public IActionResult Index(string? search, Department? department)
    {
        var records = employees.GetAll();
        var query = search?.Trim() ?? string.Empty;
        var matches = records.Where(employee =>
            (department is null || employee.Department == department) &&
            (SearchComparer.IndexOf(employee.FullName, query, CompareOptions.IgnoreCase) >= 0 ||
             SearchComparer.IndexOf(employee.RegistrationNumber, query, CompareOptions.IgnoreCase) >= 0));

        return View(new EmployeeIndexViewModel(matches.ToList(), records.Count, query, department));
    }

    [HttpGet]
    public IActionResult Create() => View(new EmployeeFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(EmployeeFormViewModel form) => Save(null, form);

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var employee = employees.Find(id);
        if (employee is null)
            return NotFound();

        ViewData["EmployeeId"] = id;
        return View(new EmployeeFormViewModel
        {
            RegistrationNumber = employee.RegistrationNumber,
            FullName = employee.FullName,
            Department = employee.Department,
            HireDate = employee.HireDate
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, EmployeeFormViewModel form) => Save(id, form);

    private IActionResult Save(int? id, EmployeeFormViewModel form)
    {
        if (id is int employeeId && employees.Find(employeeId) is null)
            return NotFound();

        ViewData["EmployeeId"] = id;
        var view = id is null ? nameof(Create) : nameof(Edit);
        if (!ModelState.IsValid)
            return View(view, form);

        if (!employees.TrySave(id, form))
        {
            ModelState.AddModelError(nameof(form.RegistrationNumber), "Bu sicil numarası zaten kullanılıyor.");
            return View(view, form);
        }

        TempData["EmployeeMessage"] = id is null ? "Personel eklendi." : "Personel bilgileri güncellendi.";
        return RedirectToAction(nameof(Index));
    }
}
