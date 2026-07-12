using Microsoft.Extensions.DependencyInjection;

public static class DependencyInjection
{

    public static IServiceCollection AddInfrastructure(
    this IServiceCollection services)
    {

        services.AddScoped<DbConnectionFactory>();

        services.AddScoped<IAuthRepository,
        AuthRepository>();


        return services;

    }

}