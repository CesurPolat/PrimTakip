using PrimTakip.Application.DTOs.Reports;
using PrimTakip.Application.Pagination;
using PrimTakip.Domain.Enums;

namespace PrimTakip.Presentation.Models;

public sealed class MonthlyBonusReportViewModel(
    DateOnly month,
    Department? department,
    PagedResult<EmployeeBonusSummaryDto> page,
    decimal totalPayable)
{
    public DateOnly Month { get; } = month;
    public Department? Department { get; } = department;
    public PagedResult<EmployeeBonusSummaryDto> Page { get; } = page;
    public List<EmployeeBonusSummaryDto> Employees => Page.Items;
    public decimal TotalPayable { get; } = totalPayable;
}
