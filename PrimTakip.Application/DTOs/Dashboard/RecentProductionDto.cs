using PrimTakip.Domain.Enums;

namespace PrimTakip.Application.DTOs.Dashboard;

public sealed class RecentProductionDto(
    string employeeName, DateOnly date, Department department, ShiftType shift, int netQuantity)
{
    public string EmployeeName { get; } = employeeName;
    public DateOnly Date { get; } = date;
    public Department Department { get; } = department;
    public ShiftType Shift { get; } = shift;
    public int NetQuantity { get; } = netQuantity;
}
