using System.ComponentModel.DataAnnotations;
using PrimTakip.Application.DTOs.Policies;
using PrimTakip.Application.Repositories;
using PrimTakip.Application.Repositories.Common;
using PrimTakip.Domain.Entities;
using PrimTakip.Domain.Enums;

namespace PrimTakip.Application.Services.Policies;

public sealed class BonusPolicyService(
    IBonusPolicyRepository generalPolicies,
    IDepartmentBonusPolicyRepository departmentPolicies,
    IUnitOfWork unitOfWork) : IBonusPolicyService
{
    private const decimal MaxMoney = 9999999999999999.99m;
    private const decimal MaxMultiplier = 99999.9999m;

    public async Task<BonusPolicySettingsDto> GetGeneralAsync(CancellationToken cancellationToken = default)
    {
        var policy = await GetActivePolicyAsync(cancellationToken);
        return new BonusPolicySettingsDto(policy.MaxDefectRate, policy.NightShiftMultiplier,
            policy.AdaptationPeriodDays, policy.AdaptationTargetMultiplier, policy.MonthlyBonusLimit);
    }

    public async Task UpdateGeneralAsync(
        BonusPolicySettingsDto settings, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(settings);
        ValidateGeneral(settings);

        var policy = await GetActivePolicyAsync(cancellationToken);
        policy.MaxDefectRate = settings.MaxDefectRate;
        policy.NightShiftMultiplier = settings.NightShiftMultiplier;
        policy.AdaptationPeriodDays = settings.AdaptationPeriodDays;
        policy.AdaptationTargetMultiplier = settings.AdaptationTargetMultiplier;
        policy.MonthlyBonusLimit = settings.MonthlyBonusLimit;

        if (!generalPolicies.Update(policy))
            throw new InvalidOperationException("Genel prim ayarları güncellenemedi.");

        await unitOfWork.SaveChangesAsync();
    }

    public async Task<List<DepartmentBonusSettingsDto>> GetDepartmentsAsync(
        CancellationToken cancellationToken = default)
    {
        var policies = await departmentPolicies.ListAsync(cancellationToken);
        return policies.OrderBy(policy => policy.Department)
            .Select(policy => new DepartmentBonusSettingsDto(policy.Department, policy.Target, policy.UnitBonus))
            .ToList();
    }

    public async Task UpdateDepartmentsAsync(
        List<DepartmentBonusSettingsDto> settings, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(settings);
        var submitted = new Dictionary<Department, DepartmentBonusSettingsDto>();

        foreach (var item in settings)
        {
            if (!Enum.IsDefined(item.Department) || !submitted.TryAdd(item.Department, item))
                throw new ValidationException("Her bölüm için bir ayar girin.");

            if (item.Target <= 0)
                throw new ValidationException("Bölüm hedefi sıfırdan büyük olmalı.");

            ValidateMoney(item.UnitBonus, "Birim prim");
        }

        var policies = await departmentPolicies.ListAsync(cancellationToken);
        if (policies.Count == 0 || submitted.Count != policies.Count ||
            policies.Any(policy => !submitted.ContainsKey(policy.Department)))
        {
            throw new ValidationException("Aktif bölüm listesi değişmiş veya gönderilen ayarlar eksik.");
        }

        foreach (var policy in policies)
        {
            var item = submitted[policy.Department];
            policy.Target = item.Target;
            policy.UnitBonus = item.UnitBonus;
        }

        if (!departmentPolicies.UpdateRange(policies))
            throw new InvalidOperationException("Bölüm prim ayarları güncellenemedi.");

        await unitOfWork.SaveChangesAsync();
    }

    private async Task<BonusPolicy> GetActivePolicyAsync(CancellationToken cancellationToken) =>
        await generalPolicies.GetActivePolicyAsync(cancellationToken)
        ?? throw new InvalidOperationException("Aktif prim politikası bulunamadı.");

    private static void ValidateGeneral(BonusPolicySettingsDto settings)
    {
        if (settings.MaxDefectRate is < 0 or > 1 || decimal.Round(settings.MaxDefectRate, 4) != settings.MaxDefectRate)
            throw new ValidationException("Hata oranı %0 ile %100 arasında ve en fazla iki ondalık basamaklı olmalı.");

        if (settings.NightShiftMultiplier is < 1 or > MaxMultiplier ||
            decimal.Round(settings.NightShiftMultiplier, 4) != settings.NightShiftMultiplier)
        {
            throw new ValidationException("Gece vardiyası ek primi sıfır veya pozitif ve en fazla iki ondalık basamaklı olmalı.");
        }

        if (settings.AdaptationPeriodDays < 0)
            throw new ValidationException("Adaptasyon süresi negatif olamaz.");

        if (settings.AdaptationTargetMultiplier is < 0 or > 1 ||
            decimal.Round(settings.AdaptationTargetMultiplier, 4) != settings.AdaptationTargetMultiplier)
        {
            throw new ValidationException("Adaptasyon hedefi %0 ile %100 arasında ve en fazla iki ondalık basamaklı olmalı.");
        }

        ValidateMoney(settings.MonthlyBonusLimit, "Aylık prim limiti");
    }

    private static void ValidateMoney(decimal value, string field)
    {
        if (value is < 0 or > MaxMoney || decimal.Round(value, 2) != value)
            throw new ValidationException($"{field} geçerli aralıkta ve en fazla iki ondalık basamaklı olmalı.");
    }
}
