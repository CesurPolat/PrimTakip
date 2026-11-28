using AutoMapper;
using System.ComponentModel.DataAnnotations;
using PrimTakip.Application.DTOs.Employees;
using PrimTakip.Application.Exceptions;
using PrimTakip.Application.Pagination;
using PrimTakip.Application.Repositories;
using PrimTakip.Application.Repositories.Common;
using PrimTakip.Domain.Entities;
using PrimTakip.Domain.Enums;

namespace PrimTakip.Application.Services.Employees;

public sealed class EmployeeService(
    IEmployeeRepository employees,
    IProductionRepository production,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IEmployeeService
{
    public async Task<List<EmployeeDto>> ListAsync(
        string? search = null,
        Department? department = null,
        CancellationToken cancellationToken = default)
    {
        ValidateDepartment(department);

        var employeesFound = await employees.ListAsync(
            string.IsNullOrWhiteSpace(search) ? null : search.Trim(), department, cancellationToken);
        return mapper.Map<List<EmployeeDto>>(employeesFound);
    }

    public async Task<PagedResult<EmployeeDto>> GetPageAsync(
        string? search, Department? department, int pageNumber, int pageSize,
        CancellationToken cancellationToken = default)
    {
        ValidateDepartment(department);

        var page = await employees.GetPageAsync(search, department, pageNumber, pageSize, cancellationToken);
        return page.Select(employee => mapper.Map<EmployeeDto>(employee));
    }

    public Task<int> CountAsync(CancellationToken cancellationToken = default) =>
        employees.CountAsync(cancellationToken);

    public async Task<bool> IsRegistrationNumberAvailableAsync(
        string? registrationNumber, int? employeeId, CancellationToken cancellationToken = default)
    {
        var number = ValidateRegistrationNumber(registrationNumber);
        var exists = employeeId is int id
            ? await employees.ExistsByRegistrationNumberAsync(number, id, cancellationToken)
            : await employees.ExistsByRegistrationNumberAsync(number, cancellationToken);

        return !exists;
    }

    public async Task<EmployeeDto> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default) =>
        mapper.Map<EmployeeDto>(await FindEmployeeAsync(id, cancellationToken));

    public async Task<EmployeeDto> CreateAsync(
        SaveEmployeeDto request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var (registrationNumber, fullName, hireDate) = Validate(
            request.RegistrationNumber, request.FullName, request.Department, request.HireDate);

        if (await employees.ExistsByRegistrationNumberAsync(registrationNumber, cancellationToken))
            throw new ConflictException("Bu sicil numarası zaten kullanılıyor.");

        var employee = new Employee
        {
            RegistrationNumber = registrationNumber,
            FullName = fullName,
            Department = request.Department,
            HireDate = hireDate
        };

        if (!await employees.AddAsync(employee))
            throw new InvalidOperationException("Personel kaydı eklenemedi.");

        await unitOfWork.SaveChangesAsync();

        return mapper.Map<EmployeeDto>(employee);
    }

    public Task<EmployeeDto> UpdateAsync(
        int id,
        SaveEmployeeDto request,
        CancellationToken cancellationToken = default) =>
        unitOfWork.ExecuteSerializableAsync(async () =>
        {
            ArgumentNullException.ThrowIfNull(request);
            var (registrationNumber, fullName, hireDate) = Validate(
                request.RegistrationNumber, request.FullName, request.Department, request.HireDate);

            var employee = await FindEmployeeAsync(id, cancellationToken);
            if (await employees.ExistsByRegistrationNumberAsync(registrationNumber, id, cancellationToken))
                throw new ConflictException("Bu sicil numarası zaten kullanılıyor.");

            var earliestProductionDate = await production.GetEarliestDateAsync(id, cancellationToken);
            if (earliestProductionDate is DateOnly firstDate && hireDate > firstDate)
                throw new ValidationException($"İşe giriş tarihi en eski üretim kaydından ({firstDate:dd.MM.yyyy}) sonra olamaz.");

            employee.RegistrationNumber = registrationNumber;
            employee.FullName = fullName;
            employee.Department = request.Department;
            employee.HireDate = hireDate;

            if (!employees.Update(employee))
                throw new InvalidOperationException("Personel kaydı güncellenemedi.");

            await unitOfWork.SaveChangesAsync();

            return mapper.Map<EmployeeDto>(employee);
        }, cancellationToken);

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!await employees.RemoveAsync(id))
            throw new NotFoundException("Personel bulunamadı.");

        await unitOfWork.SaveChangesAsync();
    }

    public async Task<List<EmployeeDto>> ListDeletedAsync(CancellationToken cancellationToken = default)
    {
        var deletedEmployees = await employees.ListDeletedAsync(cancellationToken);
        return mapper.Map<List<EmployeeDto>>(deletedEmployees);
    }

    public async Task RestoreAsync(int id, CancellationToken cancellationToken = default)
    {
        if (!await employees.RestoreAsync(id, cancellationToken))
            throw new NotFoundException("Çöp kutusunda bu personel bulunamadı.");

        await unitOfWork.SaveChangesAsync();
    }

    private async Task<Employee> FindEmployeeAsync(
        int id,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return await employees.GetById(id) ?? throw new NotFoundException("Personel bulunamadı.");
    }

    private static void ValidateDepartment(Department? department)
    {
        if (department.HasValue && !Enum.IsDefined(department.Value))
            throw new ValidationException("Geçerli bir bölüm seçin.");
    }

    private static (string RegistrationNumber, string FullName, DateOnly HireDate) Validate(
        string registrationNumber, string fullName, Department department, DateOnly? hireDate)
    {
        var cleanRegistrationNumber = ValidateRegistrationNumber(registrationNumber);

        if (string.IsNullOrWhiteSpace(fullName))
            throw new ValidationException("Ad ve soyadı girin.");

        if (!Enum.IsDefined(department))
            throw new ValidationException("Geçerli bir bölüm seçin.");

        if (hireDate is null)
            throw new ValidationException("İşe giriş tarihini girin.");

        return (cleanRegistrationNumber, fullName.Trim(), hireDate.Value);
    }

    private static string ValidateRegistrationNumber(string? registrationNumber)
    {
        if (string.IsNullOrWhiteSpace(registrationNumber))
            throw new ValidationException("Sicil numarasını girin.");

        var number = registrationNumber.Trim();
        if (number.Length > Employee.MaxRegistrationNumberLength)
            throw new ValidationException($"Sicil numarası en fazla {Employee.MaxRegistrationNumberLength} karakter olabilir.");

        return number;
    }
}
