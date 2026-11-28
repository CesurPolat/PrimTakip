using PrimTakip.Domain.Enums;

namespace PrimTakip.Application.DTOs.Productions;

public sealed class ProductionRecordDto
{
    public int Id { get; }
    public int EmployeeId { get; }
    public string EmployeeFullName { get; }
    public string EmployeeRegistrationNumber { get; }
    public DateOnly Date { get; }
    public ShiftType Shift { get; }
    public Department Department { get; }
    public int ProducedQuantity { get; }
    public int DefectiveQuantity { get; }

    public int NetQuantity => ProducedQuantity - DefectiveQuantity;

    public ProductionRecordDto(
        int id,
        int employeeId,
        string employeeFullName,
        string employeeRegistrationNumber,
        DateOnly date,
        ShiftType shift,
        int producedQuantity,
        int defectiveQuantity,
        Department department)
    {
        Id = id;
        EmployeeId = employeeId;
        EmployeeFullName = employeeFullName;
        EmployeeRegistrationNumber = employeeRegistrationNumber;
        Date = date;
        Shift = shift;
        ProducedQuantity = producedQuantity;
        DefectiveQuantity = defectiveQuantity;
        Department = department;
    }
}
