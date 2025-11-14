using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RestMini.Domain.Abstractions;
using RestMini.Infrastructure.Data;
using RestMini.Infrastructure.Repositories;

namespace RestMini.Infrastructure.DependencyInjection;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<DatabaseOptions>(configuration.GetSection(DatabaseOptions.SectionName));
        services.AddSingleton<ISqlConnectionFactory, SqlConnectionFactory>();
        services.AddScoped<IClientRepository, ClientRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IReportRepository, ReportRepository>();
        return services;
    }
}
