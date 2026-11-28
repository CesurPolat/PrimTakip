using PrimTakip.Domain.Enums;

namespace PrimTakip.Application.DTOs.Employees;

public sealed class EmployeeDto
{
    public int Id { get; }
    public string RegistrationNumber { get; }
    public string FullName { get; }
    public Department Department { get; }
    public DateOnly HireDate { get; }

    public EmployeeDto(
        int id,
        string registrationNumber,
        string fullName,
        Department department,
        DateOnly hireDate)
    {
        Id = id;
        RegistrationNumber = registrationNumber;
        FullName = fullName;
        Department = department;
        HireDate = hireDate;
    }
}
