using Microsoft.EntityFrameworkCore;
using PrimTakip.Domain.Entities;
using PrimTakip.Infrastructure.Persistence.Configurations;

namespace PrimTakip.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<ProductionRecord> ProductionRecords => Set<ProductionRecord>();
    public DbSet<BonusPolicy> BonusPolicies => Set<BonusPolicy>();
    public DbSet<DepartmentBonusPolicy> DepartmentBonusPolicies => Set<DepartmentBonusPolicy>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new EmployeeConfiguration());
        modelBuilder.ApplyConfiguration(new ProductionRecordConfiguration());
        modelBuilder.ApplyConfiguration(new BonusPolicyConfiguration());
        modelBuilder.ApplyConfiguration(new DepartmentBonusPolicyConfiguration());
    }
}
