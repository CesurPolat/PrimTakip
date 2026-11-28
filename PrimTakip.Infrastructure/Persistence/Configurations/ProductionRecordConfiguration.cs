using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrimTakip.Domain.Entities;

namespace PrimTakip.Infrastructure.Persistence.Configurations;

public sealed class ProductionRecordConfiguration : IEntityTypeConfiguration<ProductionRecord>
{
    internal const string ShiftIndexName = "IX_ProductionRecords_EmployeeId_Date_Shift";

    public void Configure(EntityTypeBuilder<ProductionRecord> builder)
    {
        builder.ToTable("ProductionRecords", table =>
        {
            table.HasCheckConstraint("CK_ProductionRecords_Quantities",
                "[ProducedQuantity] >= 0 AND [DefectiveQuantity] >= 0 AND [DefectiveQuantity] <= [ProducedQuantity]");
            table.HasCheckConstraint("CK_ProductionRecords_Shift", "[Shift] IN (1, 2)");
            table.HasCheckConstraint("CK_ProductionRecords_Department", "[Department] IN (1, 2, 3)");
        });

        builder.HasOne(record => record.Employee)
            .WithMany(employee => employee.ProductionRecords)
            .HasForeignKey(record => record.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(record => new { record.EmployeeId, record.Date, record.Shift })
            .HasDatabaseName(ShiftIndexName)
            .HasFilter("[IsDeleted] = 0")
            .IsUnique();

        builder.Ignore(record => record.NetQuantity);
    }
}
