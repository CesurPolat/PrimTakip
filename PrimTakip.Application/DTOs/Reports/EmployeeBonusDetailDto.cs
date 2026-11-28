namespace PrimTakip.Application.DTOs.Reports;

public sealed class EmployeeBonusDetailDto(
    DateOnly month,
    EmployeeBonusSummaryDto employee,
    decimal maxDefectRate,
    List<DailyBonusDetailDto> days)
{
    public DateOnly Month { get; } = month;
    public EmployeeBonusSummaryDto Employee { get; } = employee;
    public decimal MaxDefectRate { get; } = maxDefectRate;
    public List<DailyBonusDetailDto> Days { get; } = days;
}
