using Microsoft.Extensions.DependencyInjection;
using PrimTakip.Application.Mappings;

namespace PrimTakip.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        return services.AddAutoMapper(configuration =>
            configuration.AddProfile<EmployeeMappingProfile>());
    }
}
