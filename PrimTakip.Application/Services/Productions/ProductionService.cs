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
            record.Department = updated.Department;
            record.EmployeeHireDate = updated.EmployeeHireDate;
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

    public async Task<List<ProductionRecordDto>> ListDeletedAsync(CancellationToken cancellationToken = default) =>
        mapper.Map<List<ProductionRecordDto>>(await records.ListDeletedAsync(cancellationToken));

    public async Task RestoreAsync(int id, CancellationToken cancellationToken = default)
    {
        await unitOfWork.ExecuteSerializableAsync(async () =>
        {
            var record = await records.GetDeletedWithEmployeeAsync(id, cancellationToken)
                ?? throw new NotFoundException("Çöp kutusunda bu üretim kaydı bulunamadı.");

            if (record.Employee.IsDeleted)
                throw new DomainException("Bu üretim kaydını geri yüklemeden önce personeli geri yükleyin.");

            record.ValidateForHireDate(record.Employee.HireDate);
            if (await records.ExistsAsync(record.EmployeeId, record.Date, record.Shift, cancellationToken))
                throw new ConflictException("Bu personel için aynı tarih ve vardiyada aktif bir üretim kaydı var.");

            record.IsDeleted = false;
            if (!records.Update(record))
                throw new InvalidOperationException("Üretim kaydı geri yüklenemedi.");

            return await unitOfWork.SaveChangesAsync();
        }, cancellationToken);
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

        if (request.Department.HasValue && !Enum.IsDefined(request.Department.Value))
            throw new DomainException("Geçerli bir çalışılan bölüm seçin.");

        var employee = existing?.EmployeeId == request.EmployeeId
            ? existing.Employee
            : await employees.GetById(request.EmployeeId);

        if (employee is null)
            throw new DomainException("Aktif bir personel seçin.");

        var snapshot = existing?.EmployeeId == employee.Id ? existing : null;
        var record = new ProductionRecord
        {
            EmployeeId = employee.Id,
            Employee = employee,
            Department = request.Department ?? snapshot?.Department ?? employee.Department,
            EmployeeHireDate = snapshot?.EmployeeHireDate ?? employee.HireDate,
            Date = request.Date,
            Shift = request.Shift,
            ProducedQuantity = request.ProducedQuantity,
            DefectiveQuantity = request.DefectiveQuantity
        };
        var earliestAllowed = record.EmployeeHireDate > employee.HireDate
            ? record.EmployeeHireDate
            : employee.HireDate;
        record.ValidateForHireDate(earliestAllowed);

        var duplicate = existing is null
            ? await records.ExistsAsync(employee.Id, record.Date, record.Shift, cancellationToken)
            : await records.ExistsAsync(employee.Id, record.Date, record.Shift, existing.Id, cancellationToken);

        if (duplicate)
            throw new ConflictException("Bu personel için aynı tarih ve vardiyada üretim kaydı var.");

        return record;
    }
}
