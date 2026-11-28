using Microsoft.Extensions.DependencyInjection;
using PrimTakip.Application.Mappings;
using PrimTakip.Application.Services.Dashboard;
using PrimTakip.Application.Services.Employees;
using PrimTakip.Application.Services.Policies;
using PrimTakip.Application.Services.Productions;
using PrimTakip.Application.Services.Reports;
using PrimTakip.Domain.Services;

namespace PrimTakip.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IEmployeeService, EmployeeService>();
        services.AddScoped<IProductionService, ProductionService>();
        services.AddScoped<IBonusReportService, BonusReportService>();
        services.AddScoped<IBonusPolicyService, BonusPolicyService>();
        services.AddSingleton<BonusCalculator>();

        return services.AddAutoMapper(configuration =>
        {
            configuration.AddProfile<EmployeeMappingProfile>();
            configuration.AddProfile<ProductionMappingProfile>();
        });
    }
}
