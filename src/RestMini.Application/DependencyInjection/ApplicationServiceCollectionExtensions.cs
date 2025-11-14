using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RestMini.Application.Options;
using RestMini.Application.Security;
using RestMini.Application.Services.Clients;
using RestMini.Application.Services.Orders;
using RestMini.Application.Services.Reports;

namespace RestMini.Application.DependencyInjection;

public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationLayer(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<ApiKeyOptions>(configuration.GetSection(ApiKeyOptions.SectionName));
        services.AddSingleton<IApiKeyValidator, ApiKeyValidator>();
        services.AddScoped<IClientService, ClientService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IReportService, ReportService>();
        return services;
    }
}
