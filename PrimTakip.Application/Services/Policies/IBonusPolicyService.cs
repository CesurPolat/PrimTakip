using PrimTakip.Application.DTOs.Policies;

namespace PrimTakip.Application.Services.Policies;

public interface IBonusPolicyService
{
    Task<BonusPolicySettingsDto> GetGeneralAsync(CancellationToken cancellationToken = default);

    Task UpdateGeneralAsync(BonusPolicySettingsDto settings, CancellationToken cancellationToken = default);

    Task<List<DepartmentBonusSettingsDto>> GetDepartmentsAsync(CancellationToken cancellationToken = default);

    Task UpdateDepartmentsAsync(
        List<DepartmentBonusSettingsDto> settings, CancellationToken cancellationToken = default);
}
