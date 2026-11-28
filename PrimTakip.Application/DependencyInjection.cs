using Microsoft.Extensions.DependencyInjection;
using PrimTakip.Application.Mappings;
using PrimTakip.Application.Services.Employees;
using PrimTakip.Application.Services.Productions;

namespace PrimTakip.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IEmployeeService, EmployeeService>();
        services.AddScoped<IProductionService, ProductionService>();

        return services.AddAutoMapper(configuration =>
        {
            configuration.AddProfile<EmployeeMappingProfile>();
            configuration.AddProfile<ProductionMappingProfile>();
        });
    }
}
