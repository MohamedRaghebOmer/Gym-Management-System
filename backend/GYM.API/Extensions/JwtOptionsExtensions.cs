using GYM.Infrastructure.Authentication.JWT;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace GYM.API.Extensions;

/// <summary>
///     Provides extension methods for configuring JWT options in the service collection.
/// </summary>
public static class JwtOptionsExtensions
{
    /// <summary>
    ///     Adds JWT configuration and key material to the service collection.
    /// </summary>
    /// <param name="configuration">Application configuration.</param>
    /// <param name="services">The service collection to add the JWT configuration to.</param>
    /// <returns>The updated service collection.</returns>
    public static IServiceCollection AddJwt(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<JwtOptions>()
            .BindConfiguration(JwtOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<JwtKeyMaterial>(sp =>
            JwtKeyMaterial.Load(
                sp.GetRequiredService<IOptions<JwtOptions>>().Value,
                configuration));

        return services;
    }
}