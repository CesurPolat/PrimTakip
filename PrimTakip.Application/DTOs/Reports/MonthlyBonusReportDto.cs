using PrimTakip.Domain.Enums;

namespace PrimTakip.Application.DTOs.Reports;

public sealed class MonthlyBonusReportDto(
    DateOnly month,
    Department? department,
    List<EmployeeBonusSummaryDto> employees)
{
    public DateOnly Month { get; } = month;
    public Department? Department { get; } = department;
    public List<EmployeeBonusSummaryDto> Employees { get; } = employees;
    public decimal TotalPayable => Employees.Sum(employee => employee.Result.FinalBonus);
}
