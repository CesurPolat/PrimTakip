using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PrimTakip.Application.Repositories;
using PrimTakip.Application.Repositories.Common;
using PrimTakip.Infrastructure.Persistence;
using PrimTakip.Infrastructure.Persistence.Seed;
using PrimTakip.Infrastructure.Repositories;

namespace PrimTakip.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));
        services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        services.AddScoped<IProductionRepository, ProductionRepository>();
        services.AddScoped<IBonusPolicyRepository, BonusPolicyRepository>();
        services.AddScoped<IDepartmentBonusPolicyRepository, DepartmentBonusPolicyRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<DemoEmployeeSeeder>();
        services.AddScoped<DemoProductionSeeder>();
        services.AddScoped<PaginationDemoSeeder>();

        return services;
    }
}
