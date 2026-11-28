using PrimTakip.Domain.Enums;

namespace PrimTakip.Application.DTOs.Employees;

public sealed class SaveEmployeeDto
{
    public string RegistrationNumber { get; }
    public string FullName { get; }
    public Department Department { get; }
    public DateOnly? HireDate { get; }

    public SaveEmployeeDto(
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
