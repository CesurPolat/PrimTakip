using PrimTakip.Application.DTOs.Employees;
using PrimTakip.Domain.Enums;

namespace PrimTakip.Application.Services.Employees;

public interface IEmployeeService
{
    Task<List<EmployeeDto>> ListAsync(
        string? search = null,
        Department? department = null,
        CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<EmployeeDto> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<EmployeeDto> CreateAsync(
        CreateEmployeeDto request,
        CancellationToken cancellationToken = default);

    Task<EmployeeDto> UpdateAsync(
        int id,
        UpdateEmployeeDto request,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<List<EmployeeDto>> ListDeletedAsync(CancellationToken cancellationToken = default);

    Task RestoreAsync(int id, CancellationToken cancellationToken = default);
}
