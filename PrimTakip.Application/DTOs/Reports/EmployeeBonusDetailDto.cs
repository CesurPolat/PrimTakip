namespace PrimTakip.Application.DTOs.Reports;

public sealed class EmployeeBonusDetailDto(
    DateOnly month,
    EmployeeBonusSummaryDto employee,
    DateOnly hireDate,
    List<DailyBonusDetailDto> days)
{
    public DateOnly Month { get; } = month;
    public EmployeeBonusSummaryDto Employee { get; } = employee;
    public DateOnly HireDate { get; } = hireDate;
    public List<DailyBonusDetailDto> Days { get; } = days;
}
