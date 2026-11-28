using PrimTakip.Domain.Enums;

namespace PrimTakip.Application.DTOs.Policies;

public sealed class DepartmentBonusSettingsDto(Department department, int target, decimal unitBonus)
{
    public Department Department { get; } = department;
    public int Target { get; } = target;
    public decimal UnitBonus { get; } = unitBonus;
}
