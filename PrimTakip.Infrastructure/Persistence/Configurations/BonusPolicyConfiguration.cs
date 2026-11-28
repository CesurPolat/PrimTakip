using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrimTakip.Domain.Entities;

namespace PrimTakip.Infrastructure.Persistence.Configurations;

public sealed class BonusPolicyConfiguration : IEntityTypeConfiguration<BonusPolicy>
{
    public void Configure(EntityTypeBuilder<BonusPolicy> builder)
    {
        builder.Property(policy => policy.MaxDefectRate).HasPrecision(9, 4);
        builder.Property(policy => policy.NightShiftMultiplier).HasPrecision(9, 4);
        builder.Property(policy => policy.AdaptationTargetMultiplier).HasPrecision(9, 4);
        builder.Property(policy => policy.MonthlyBonusLimit).HasPrecision(18, 2);

        builder.HasIndex(policy => policy.IsDeleted)
            .HasFilter("[IsDeleted] = 0")
            .IsUnique();

        var seedDate = new DateTime(2026, 11, 28);
        builder.HasData(new BonusPolicy
        {
            Id = 1,
            MaxDefectRate = 0.05m,
            NightShiftMultiplier = 1.20m,
            AdaptationPeriodDays = 30,
            AdaptationTargetMultiplier = 0.70m,
            MonthlyBonusLimit = 5000m,
            CreatedDate = seedDate,
            ModifiedDate = seedDate
        });
    }
}
