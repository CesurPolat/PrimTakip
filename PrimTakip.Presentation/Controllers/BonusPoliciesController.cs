using System.ComponentModel.DataAnnotations;
using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using PrimTakip.Application.DTOs.Policies;
using PrimTakip.Application.Services.Policies;
using PrimTakip.Presentation.Models;

namespace PrimTakip.Presentation.Controllers;

public class BonusPoliciesController(IBonusPolicyService policies) : Controller
{
    private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");
    private const NumberStyles PolicyNumberStyles =
        NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var policy = await policies.GetGeneralAsync(cancellationToken);
        return View(new BonusPolicyFormViewModel
        {
            MaxDefectRatePercent = DisplayDecimal(policy.MaxDefectRate * 100),
            NightShiftBonusPercent = DisplayDecimal((policy.NightShiftMultiplier - 1) * 100),
            AdaptationPeriodDays = policy.AdaptationPeriodDays,
            AdaptationTargetPercent = DisplayDecimal(policy.AdaptationTargetMultiplier * 100),
            MonthlyBonusLimit = DisplayDecimal(policy.MonthlyBonusLimit)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(BonusPolicyFormViewModel form, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View(form);

        var defectRate = ReadNumber(form.MaxDefectRatePercent, nameof(form.MaxDefectRatePercent));
        var nightBonus = ReadNumber(form.NightShiftBonusPercent, nameof(form.NightShiftBonusPercent));
        var adaptationTarget = ReadNumber(form.AdaptationTargetPercent, nameof(form.AdaptationTargetPercent));
        var limit = ReadNumber(form.MonthlyBonusLimit, nameof(form.MonthlyBonusLimit));

        if (!ModelState.IsValid)
            return View(form);

        try
        {
            await policies.UpdateGeneralAsync(new BonusPolicySettingsDto(
                defectRate / 100, 1 + nightBonus / 100, form.AdaptationPeriodDays!.Value,
                adaptationTarget / 100, limit), cancellationToken);
        }
        catch (ValidationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return View(form);
        }

        TempData["PolicyMessage"] = "Genel prim ayarları kaydedildi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Departments(CancellationToken cancellationToken)
    {
        var settings = await policies.GetDepartmentsAsync(cancellationToken);
        return View(new DepartmentBonusSettingsViewModel
        {
            Items = settings.Select(item => new DepartmentBonusFormViewModel
            {
                Department = item.Department,
                Target = item.Target,
                UnitBonus = DisplayDecimal(item.UnitBonus)
            }).ToList()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Departments(
        DepartmentBonusSettingsViewModel form, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View(form);

        var settings = new List<DepartmentBonusSettingsDto>();
        for (var i = 0; i < form.Items.Count; i++)
        {
            var item = form.Items[i];
            var bonus = ReadNumber(item.UnitBonus, $"Items[{i}].{nameof(item.UnitBonus)}");
            settings.Add(new DepartmentBonusSettingsDto(item.Department, item.Target!.Value, bonus));
        }

        if (!ModelState.IsValid)
            return View(form);

        try
        {
            await policies.UpdateDepartmentsAsync(settings, cancellationToken);
        }
        catch (ValidationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return View(form);
        }

        TempData["PolicyMessage"] = "Bölüm prim ayarları kaydedildi.";
        return RedirectToAction(nameof(Departments));
    }

    private decimal ReadNumber(string? input, string key)
    {
        var value = input?.Trim();
        if (decimal.TryParse(value, PolicyNumberStyles, Turkish, out var number) ||
            decimal.TryParse(value, PolicyNumberStyles, CultureInfo.InvariantCulture, out number))
        {
            return number;
        }

        ModelState.AddModelError(key, "Geçerli bir sayı girin.");
        return 0;
    }

    private static string DisplayDecimal(decimal value) => value.ToString("0.##", Turkish);
}
