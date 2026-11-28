using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrimTakip.Domain.Entities;
using PrimTakip.Domain.Enums;

namespace PrimTakip.Infrastructure.Persistence.Configurations;

public sealed class DepartmentBonusPolicyConfiguration : IEntityTypeConfiguration<DepartmentBonusPolicy>
{
    public void Configure(EntityTypeBuilder<DepartmentBonusPolicy> builder)
    {
        builder.Property(policy => policy.UnitBonus).HasPrecision(18, 2);

        builder.HasIndex(policy => new { policy.Department, policy.EffectiveFrom });

        builder.HasData(
            DefaultPolicy(1, Department.Cutting, 400, 0.80m),
            DefaultPolicy(2, Department.Sewing, 250, 1.50m),
            DefaultPolicy(3, Department.Packing, 600, 0.40m));
    }

    private static DepartmentBonusPolicy DefaultPolicy(int id, Department department, int target, decimal unitBonus)
    {
        var seedDate = new DateTime(2026, 11, 28);

        return new DepartmentBonusPolicy
        {
            Id = id,
            EffectiveFrom = DateOnly.MinValue,
            Department = department,
            Target = target,
            UnitBonus = unitBonus,
            CreatedDate = seedDate,
            ModifiedDate = seedDate
        };
    }
}
