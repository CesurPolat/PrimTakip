using PrimTakip.Application.DTOs.Employees;
using PrimTakip.Application.Pagination;
using PrimTakip.Domain.Enums;

namespace PrimTakip.Application.Services.Employees;

public interface IEmployeeService
{
    Task<List<EmployeeDto>> ListAsync(
        string? search = null,
        Department? department = null,
        CancellationToken cancellationToken = default);

    Task<PagedResult<EmployeeDto>> GetPageAsync(
        string? search, Department? department, int pageNumber, int pageSize,
        CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<bool> IsRegistrationNumberAvailableAsync(
        string? registrationNumber, int? employeeId, CancellationToken cancellationToken = default);

    Task<EmployeeDto> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<EmployeeDto> CreateAsync(
        SaveEmployeeDto request,
        CancellationToken cancellationToken = default);

    Task<EmployeeDto> UpdateAsync(
        int id,
        SaveEmployeeDto request,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<List<EmployeeDto>> ListDeletedAsync(CancellationToken cancellationToken = default);

    Task RestoreAsync(int id, CancellationToken cancellationToken = default);
}
