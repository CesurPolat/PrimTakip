using PrimTakip.Application.DTOs.Reports;
using PrimTakip.Domain.Enums;

namespace PrimTakip.Application.Services.Reports;

public interface IBonusReportService
{
    Task<MonthlyBonusReportDto> GetMonthlyReportAsync(
        DateOnly month,
        Department? department,
        CancellationToken cancellationToken = default);

    Task<EmployeeBonusDetailDto> GetEmployeeDetailAsync(
        int employeeId,
        DateOnly month,
        CancellationToken cancellationToken = default);
}
