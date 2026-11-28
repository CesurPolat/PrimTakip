using PrimTakip.Domain.Enums;

namespace PrimTakip.Application.DTOs.Productions;

public sealed class SaveProductionRecordDto
{
    public int EmployeeId { get; }
    public DateOnly Date { get; }
    public ShiftType Shift { get; }
    public Department? Department { get; }
    public int ProducedQuantity { get; }
    public int DefectiveQuantity { get; }

    public SaveProductionRecordDto(
        int employeeId,
        DateOnly date,
        ShiftType shift,
        int producedQuantity,
        int defectiveQuantity,
        Department? department = null)
    {
        EmployeeId = employeeId;
        Date = date;
        Shift = shift;
        ProducedQuantity = producedQuantity;
        DefectiveQuantity = defectiveQuantity;
        Department = department;
    }
}
