using PrimTakip.Application.DTOs.Dashboard;

namespace PrimTakip.Application.Services.Dashboard;

public interface IDashboardService
{
    Task<DashboardSummaryDto> GetSummaryAsync(DateOnly today, CancellationToken cancellationToken = default);
}
