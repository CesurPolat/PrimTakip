namespace PrimTakip.Application.DTOs.Policies;

public sealed class BonusPolicySettingsDto(
    decimal maxDefectRate,
    decimal nightShiftMultiplier,
    int adaptationPeriodDays,
    decimal adaptationTargetMultiplier,
    decimal monthlyBonusLimit)
{
    public decimal MaxDefectRate { get; } = maxDefectRate;
    public decimal NightShiftMultiplier { get; } = nightShiftMultiplier;
    public int AdaptationPeriodDays { get; } = adaptationPeriodDays;
    public decimal AdaptationTargetMultiplier { get; } = adaptationTargetMultiplier;
    public decimal MonthlyBonusLimit { get; } = monthlyBonusLimit;
}
