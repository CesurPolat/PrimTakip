using PrimTakip.Domain.Enums;

namespace PrimTakip.Application.DTOs.Productions;

public sealed class ProductionTotalsDto(DateOnly date, Department department, long netQuantity)
{
    public DateOnly Date { get; } = date;
    public Department Department { get; } = department;
    public long NetQuantity { get; } = netQuantity;
}
