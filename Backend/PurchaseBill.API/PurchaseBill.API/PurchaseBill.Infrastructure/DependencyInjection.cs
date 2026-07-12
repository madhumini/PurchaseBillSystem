using Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;
using PurchaseBill.Application.Interfaces;
using PurchaseBill.Infrastructure.Repositories;

namespace PurchaseBill.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services)
    {
        services.AddScoped<DbConnectionFactory>();

        services.AddHttpClient();

        services.AddScoped<IAuthRepository, AuthRepository>();
        services.AddScoped<ILocationRepository, LocationRepository>();
        services.AddScoped<IPurchaseRepository, PurchaseRepository>();

        return services;
    }
}