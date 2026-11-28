using Microsoft.Extensions.DependencyInjection;
using PrimTakip.Application.Mappings;
using PrimTakip.Application.Services.Employees;

namespace PrimTakip.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IEmployeeService, EmployeeService>();

        return services.AddAutoMapper(configuration =>
            configuration.AddProfile<EmployeeMappingProfile>());
    }
}
