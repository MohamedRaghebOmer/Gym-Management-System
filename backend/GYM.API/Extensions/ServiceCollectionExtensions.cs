using GYM.API.Authorization;
using GYM.API.ExceptionHandling;
using GYM.API.HealthChecks;
using GYM.Application;
using GYM.Infrastructure;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Extensions.Diagnostics.HealthChecks;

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
            .AddExceptionHandler<GlobalExceptionHandler>()
            .AddSwaggerDocumentation()
            .AddHealthChecks()
            .AddCheck<RedisHealthCheck>(
                "redis",
                failureStatus: HealthStatus.Unhealthy,
                tags: ["ready", "redis"]);

        services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders =
                ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
            options.KnownIPNetworks.Clear();
            options.KnownProxies.Clear();
        });

        services.AddHttpContextAccessor();
        services.AddSingleton<GYM.Infrastructure.Services.Email.IEmailVerificationUrlResolver, EmailVerificationUrlResolver>();

        // Add TimeProvider as a singleton service to provide the current time.
        services.AddSingleton(TimeProvider.System);

        return services;
    }
}