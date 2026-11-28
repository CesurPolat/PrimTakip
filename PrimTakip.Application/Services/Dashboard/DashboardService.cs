using PrimTakip.Application.DTOs.Dashboard;
using PrimTakip.Application.Repositories;
using PrimTakip.Application.Services.Reports;
using PrimTakip.Domain.Enums;

namespace PrimTakip.Application.Services.Dashboard;

public sealed class DashboardService(
    IEmployeeRepository employees,
    IProductionRepository production,
    IBonusReportService reports) : IDashboardService
{
    public async Task<DashboardSummaryDto> GetSummaryAsync(DateOnly today, CancellationToken cancellationToken = default)
    {
        const int dayCount = 7;
        const int recentRecordCount = 5;

        var firstDay = today.AddDays(1 - dayCount);
        var totals = await production.GetNetTotalsAsync(firstDay, today, cancellationToken);
        var totalsByDate = totals.ToLookup(total => total.Date);
        var totalsByDepartment = totals.ToLookup(total => total.Department);

        var dailyProduction = Enumerable.Range(0, dayCount)
            .Select(firstDay.AddDays)
            .ToDictionary(date => date, date => totalsByDate[date].Sum(total => total.NetQuantity));
        var departmentProduction = Enum.GetValues<Department>()
            .ToDictionary(department => department, department => totalsByDepartment[department].Sum(total => total.NetQuantity));

        var employeeCount = await employees.CountAsync(cancellationToken);
        var report = await reports.GetMonthlyReportAsync(today, null, cancellationToken);
        var records = await production.GetRecentAsync(recentRecordCount, cancellationToken);
        var recentProduction = records.Select(record => new RecentProductionDto(
            record.Employee.FullName, record.Date, record.Employee.Department, record.Shift, record.NetQuantity)).ToList();

        return new DashboardSummaryDto(
            today, employeeCount, report.TotalPayable, dailyProduction, departmentProduction, recentProduction);
    }
}
