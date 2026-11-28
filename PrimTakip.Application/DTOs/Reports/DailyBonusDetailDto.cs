using PrimTakip.Domain.Enums;
using PrimTakip.Domain.Results;

namespace PrimTakip.Application.DTOs.Reports;

public sealed class DailyBonusDetailDto(
    DateOnly date,
    ShiftType? shift = null,
    int? producedQuantity = null,
    int? defectiveQuantity = null,
    DailyBonusResult? result = null,
    decimal maxDefectRate = 0,
    decimal adaptationTargetMultiplier = 1,
    Department? department = null)
{
    public DateOnly Date { get; } = date;
    public ShiftType? Shift { get; } = shift;
    public int? ProducedQuantity { get; } = producedQuantity;
    public int? DefectiveQuantity { get; } = defectiveQuantity;
    public DailyBonusResult? Result { get; } = result;
    public decimal MaxDefectRate { get; } = maxDefectRate;
    public decimal AdaptationTargetMultiplier { get; } = adaptationTargetMultiplier;
    public Department? Department { get; } = department;
}
