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
    private const decimal MaxNightShiftMultiplier = 11m;
    private const decimal MaxUnitBonus = 1_000_000m;

    public async Task<BonusPolicySettingsDto> GetGeneralAsync(CancellationToken cancellationToken = default)
    {
        var policy = await GetLatestPolicyAsync(cancellationToken);
        return new BonusPolicySettingsDto(policy.MaxDefectRate, policy.NightShiftMultiplier,
            policy.AdaptationPeriodDays, policy.AdaptationTargetMultiplier, policy.MonthlyBonusLimit);
    }

    public async Task UpdateGeneralAsync(
        BonusPolicySettingsDto settings, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(settings);
        ValidateGeneral(settings);

        var policy = new BonusPolicy
        {
            EffectiveFrom = NextEffectiveDate(),
            MaxDefectRate = settings.MaxDefectRate,
            NightShiftMultiplier = settings.NightShiftMultiplier,
            AdaptationPeriodDays = settings.AdaptationPeriodDays,
            AdaptationTargetMultiplier = settings.AdaptationTargetMultiplier,
            MonthlyBonusLimit = settings.MonthlyBonusLimit
        };

        if (!await generalPolicies.AddAsync(policy))
            throw new InvalidOperationException("Genel prim ayarları güncellenemedi.");

        await unitOfWork.SaveChangesAsync();
    }

    public async Task<List<DepartmentBonusSettingsDto>> GetDepartmentsAsync(
        CancellationToken cancellationToken = default)
    {
        var policies = await GetLatestDepartmentPoliciesAsync(cancellationToken);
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
            if (item.UnitBonus > MaxUnitBonus)
                throw new ValidationException("Birim prim en fazla 1.000.000 TL olabilir.");
        }

        var policies = await GetLatestDepartmentPoliciesAsync(cancellationToken);
        if (policies.Count == 0 || submitted.Count != policies.Count ||
            policies.Any(policy => !submitted.ContainsKey(policy.Department)))
        {
            throw new ValidationException("Aktif bölüm listesi değişmiş veya gönderilen ayarlar eksik.");
        }

        var effectiveFrom = NextEffectiveDate();
        var versions = submitted.Values.Select(item => new DepartmentBonusPolicy
        {
            EffectiveFrom = effectiveFrom,
            Department = item.Department,
            Target = item.Target,
            UnitBonus = item.UnitBonus
        }).ToList();

        if (!await departmentPolicies.AddRangeAsync(versions))
            throw new InvalidOperationException("Bölüm prim ayarları güncellenemedi.");

        await unitOfWork.SaveChangesAsync();
    }

    private static DateOnly NextEffectiveDate() => DateOnly.FromDateTime(DateTime.Today).AddDays(1);

    private async Task<BonusPolicy> GetLatestPolicyAsync(CancellationToken cancellationToken) =>
        (await generalPolicies.ListThroughAsync(DateOnly.MaxValue, cancellationToken)).FirstOrDefault()
        ?? throw new InvalidOperationException("Prim politikası bulunamadı.");

    private async Task<List<DepartmentBonusPolicy>> GetLatestDepartmentPoliciesAsync(CancellationToken cancellationToken) =>
        (await departmentPolicies.ListThroughAsync(DateOnly.MaxValue, cancellationToken))
            .DistinctBy(policy => policy.Department).ToList();

    private static void ValidateGeneral(BonusPolicySettingsDto settings)
    {
        if (settings.MaxDefectRate is < 0 or > 1 || decimal.Round(settings.MaxDefectRate, 4) != settings.MaxDefectRate)
            throw new ValidationException("Hata oranı %0 ile %100 arasında ve en fazla iki ondalık basamaklı olmalı.");

        if (settings.NightShiftMultiplier is < 1 or > MaxNightShiftMultiplier ||
            decimal.Round(settings.NightShiftMultiplier, 4) != settings.NightShiftMultiplier)
        {
            throw new ValidationException("Gece vardiyası ek primi %0 ile %1000 arasında ve en fazla iki ondalık basamaklı olmalı.");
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
