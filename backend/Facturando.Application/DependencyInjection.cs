using Facturando.Application.Contracts;
using Facturando.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Facturando.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IInvoiceService, InvoiceService>();
        return services;
    }
}
