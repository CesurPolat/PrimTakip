using AutoMapper;
using PrimTakip.Application.DTOs.Productions;
using PrimTakip.Application.Exceptions;
using PrimTakip.Application.Pagination;
using PrimTakip.Application.Repositories;
using PrimTakip.Application.Repositories.Common;
using PrimTakip.Domain.Entities;
using PrimTakip.Domain.Enums;
using PrimTakip.Domain.Exceptions;

namespace PrimTakip.Application.Services.Productions;

public sealed class ProductionService(
    IProductionRepository records,
    IEmployeeRepository employees,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IProductionService
{
    public async Task<List<ProductionRecordDto>> ListAsync(
        string? search,
        DateOnly? date,
        ShiftType? shift,
        CancellationToken cancellationToken = default)
    {
        ValidateShift(shift);

        var items = await records.ListAsync(search?.Trim(), date, shift, cancellationToken);
        return mapper.Map<List<ProductionRecordDto>>(items);
    }

    public async Task<PagedResult<ProductionRecordDto>> GetPageAsync(
        string? search, DateOnly? date, ShiftType? shift, int pageNumber, int pageSize,
        CancellationToken cancellationToken = default)
    {
        ValidateShift(shift);

        var page = await records.GetPageAsync(search, date, shift, pageNumber, pageSize, cancellationToken);
        return page.Select(record => mapper.Map<ProductionRecordDto>(record));
    }

    public async Task<ProductionRecordDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return mapper.Map<ProductionRecordDto>(await FindAsync(id, cancellationToken));
    }

    public Task<ProductionRecordDto> CreateAsync(
        SaveProductionRecordDto request,
        CancellationToken cancellationToken = default) =>
        unitOfWork.ExecuteSerializableAsync(async () =>
        {
            var record = await PrepareAsync(request, null, cancellationToken);

            if (!await records.AddAsync(record))
                throw new InvalidOperationException("Üretim kaydı eklenemedi.");

            await unitOfWork.SaveChangesAsync();
            return mapper.Map<ProductionRecordDto>(record);
        }, cancellationToken);

    public Task<ProductionRecordDto> UpdateAsync(
        int id,
        SaveProductionRecordDto request,
        CancellationToken cancellationToken = default) =>
        unitOfWork.ExecuteSerializableAsync(async () =>
        {
            var record = await FindAsync(id, cancellationToken);
            var updated = await PrepareAsync(request, record, cancellationToken);

            record.EmployeeId = updated.EmployeeId;
            record.Employee = updated.Employee;
            record.Date = updated.Date;
            record.Shift = updated.Shift;
            record.ProducedQuantity = updated.ProducedQuantity;
            record.DefectiveQuantity = updated.DefectiveQuantity;

            if (!records.Update(record))
                throw new InvalidOperationException("Üretim kaydı güncellenemedi.");

            await unitOfWork.SaveChangesAsync();
            return mapper.Map<ProductionRecordDto>(record);
        }, cancellationToken);

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!await records.RemoveAsync(id))
            throw new NotFoundException("Üretim kaydı bulunamadı.");

        await unitOfWork.SaveChangesAsync();
    }

    private static void ValidateShift(ShiftType? shift)
    {
        if (shift.HasValue && !Enum.IsDefined(shift.Value))
            throw new DomainException("Geçersiz vardiya türü.");
    }

    private async Task<ProductionRecord> FindAsync(int id, CancellationToken cancellationToken) =>
        await records.GetWithEmployeeAsync(id, cancellationToken)
        ?? throw new NotFoundException("Üretim kaydı bulunamadı.");

    private async Task<ProductionRecord> PrepareAsync(
        SaveProductionRecordDto request,
        ProductionRecord? existing,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        cancellationToken.ThrowIfCancellationRequested();

        var employee = existing?.EmployeeId == request.EmployeeId
            ? existing.Employee
            : await employees.GetById(request.EmployeeId);

        if (employee is null)
            throw new DomainException("Aktif bir personel seçin.");

        var record = new ProductionRecord
        {
            EmployeeId = employee.Id,
            Employee = employee,
            Date = request.Date,
            Shift = request.Shift,
            ProducedQuantity = request.ProducedQuantity,
            DefectiveQuantity = request.DefectiveQuantity
        };
        record.ValidateForHireDate(employee.HireDate);

        var duplicate = existing is null
            ? await records.ExistsAsync(employee.Id, record.Date, record.Shift, cancellationToken)
            : await records.ExistsAsync(employee.Id, record.Date, record.Shift, existing.Id, cancellationToken);

        if (duplicate)
            throw new ConflictException("Bu personel için aynı tarih ve vardiyada üretim kaydı var.");

        return record;
    }
}
