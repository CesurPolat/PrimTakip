using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrimTakip.Domain.Entities;

namespace PrimTakip.Infrastructure.Persistence.Configurations;

public sealed class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.Property(employee => employee.RegistrationNumber)
            .IsRequired()
            .HasMaxLength(Employee.MaxRegistrationNumberLength)
            .UseCollation("Latin1_General_100_CI_AS_SC");
        builder.Property(employee => employee.FullName).IsRequired();

        builder.HasIndex(employee => employee.RegistrationNumber).IsUnique();
    }
}
