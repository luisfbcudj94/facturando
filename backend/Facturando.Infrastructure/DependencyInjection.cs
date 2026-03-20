using Facturando.Application.Contracts;
using Facturando.Infrastructure.Integrations;
using Facturando.Infrastructure.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Facturando.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<DianOptions>(configuration.GetSection(DianOptions.SectionName));
        services.AddHttpClient(nameof(SoapDianGateway));

        var mode = configuration.GetSection(DianOptions.SectionName).GetValue<string>("Mode") ?? "Mock";
        if (mode.Equals("Mock", StringComparison.OrdinalIgnoreCase))
        {
            services.AddScoped<IDianGateway, MockDianGateway>();
        }
        else
        {
            services.AddScoped<IDianGateway, SoapDianGateway>();
        }

        return services;
    }
}
