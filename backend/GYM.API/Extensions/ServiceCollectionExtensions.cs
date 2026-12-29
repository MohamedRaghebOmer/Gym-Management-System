using GYM.API.Authorization;
using GYM.Application;
using GYM.Infrastructure;

namespace GYM.API.Extensions;

internal static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApiServices(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        services
            .AddApplication()
            .AddInfrastructure(configuration)
            .AddApiAuthentication()
            .AddApiAuthorization()
            .AddApiVersioning()
            .AddJwt(configuration)
            .AddApiDatabase(configuration)
            .AddApiCors(environment)
            .AddApiRateLimiting()
            .AddApiOpenApi()
            .AddValidation()
            .AddResponseCompression()
            .AddProblemDetails()
            .AddSwaggerDocumentation()
            .AddHealthChecks();

        // Add TimeProvider as a singleton service to provide the current time.
        services.AddSingleton(TimeProvider.System);

        return services;
    }
}