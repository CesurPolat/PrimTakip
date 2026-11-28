using PrimTakip.Domain.Enums;

namespace PrimTakip.Application.DTOs.Dashboard;

public sealed class DashboardSummaryDto(
    DateOnly today,
    int employeeCount,
    decimal monthlyBonus,
    Dictionary<DateOnly, long> dailyProduction,
    Dictionary<Department, long> departmentProduction,
    List<RecentProductionDto> recentProduction)
{
    public DateOnly Today { get; } = today;
    public int EmployeeCount { get; } = employeeCount;
    public decimal MonthlyBonus { get; } = monthlyBonus;
    public Dictionary<DateOnly, long> DailyProduction { get; } = dailyProduction;
    public Dictionary<Department, long> DepartmentProduction { get; } = departmentProduction;
    public List<RecentProductionDto> RecentProduction { get; } = recentProduction;

    public long TodayNetProduction => DailyProduction[Today];
    public long WeeklyNetProduction => DailyProduction.Values.Sum();
}
