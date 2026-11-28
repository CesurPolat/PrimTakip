using PrimTakip.Domain.Enums;
using PrimTakip.Domain.Results;

namespace PrimTakip.Application.DTOs.Reports;

public sealed class EmployeeBonusSummaryDto(
    int employeeId,
    string registrationNumber,
    string fullName,
    Department department,
    MonthlyBonusResult result)
{
    public int EmployeeId { get; } = employeeId;
    public string RegistrationNumber { get; } = registrationNumber;
    public string FullName { get; } = fullName;
    public Department Department { get; } = department;
    public MonthlyBonusResult Result { get; } = result;
}
