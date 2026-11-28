using PrimTakip.Application.DTOs.Productions;
using PrimTakip.Application.Pagination;
using PrimTakip.Domain.Enums;

namespace PrimTakip.Application.Services.Productions;

public interface IProductionService
{
    Task<List<ProductionRecordDto>> ListAsync(
        string? search,
        DateOnly? date,
        ShiftType? shift,
        CancellationToken cancellationToken = default);

    Task<PagedResult<ProductionRecordDto>> GetPageAsync(
        string? search, DateOnly? date, ShiftType? shift, int pageNumber, int pageSize,
        CancellationToken cancellationToken = default);

    Task<ProductionRecordDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<ProductionRecordDto> CreateAsync(
        SaveProductionRecordDto request,
        CancellationToken cancellationToken = default);

    Task<ProductionRecordDto> UpdateAsync(
        int id,
        SaveProductionRecordDto request,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<List<ProductionRecordDto>> ListDeletedAsync(CancellationToken cancellationToken = default);

    Task RestoreAsync(int id, CancellationToken cancellationToken = default);
}
