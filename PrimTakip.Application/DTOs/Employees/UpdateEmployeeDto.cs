using PrimTakip.Domain.Enums;

namespace PrimTakip.Application.DTOs.Employees;

public sealed class UpdateEmployeeDto
{
    public string RegistrationNumber { get; }
    public string FullName { get; }
    public Department Department { get; }
    public DateOnly? HireDate { get; }

    public UpdateEmployeeDto(
        string registrationNumber,
        string fullName,
        Department department,
        DateOnly? hireDate)
    {
        RegistrationNumber = registrationNumber;
        FullName = fullName;
        Department = department;
        HireDate = hireDate;
    }
}
