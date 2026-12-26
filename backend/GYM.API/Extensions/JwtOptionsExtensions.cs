using System.Security.Cryptography;
using System.Text;
using GYM.Infrastructure.Authentication.JWT;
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
    /// <param name="services">The service collection to add the JWT configuration to.</param>
    /// <returns>The updated service collection.</returns>
    public static IServiceCollection AddJwt(
        this IServiceCollection services)
    {
        services.AddOptions<JwtOptions>()
            .BindConfiguration(JwtOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<JwtKeyMaterial>(sp =>
        {
            var options = sp.GetRequiredService<IOptions<JwtOptions>>().Value;

            var privateKeyBase64 = Environment.GetEnvironmentVariable(
                                       "JWT_PRIVATE_KEY_BASE64")
                                   ?? throw new InvalidOperationException(
                                       "JWT private key environment variable is missing.");

            var publicKeyBase64 = Environment.GetEnvironmentVariable(
                                      "JWT_PUBLIC_KEY_BASE64")
                                  ?? throw new InvalidOperationException(
                                      "JWT public key environment variable is missing.");

            var privateKey = Encoding.UTF8.GetString(
                Convert.FromBase64String(privateKeyBase64));

            var publicKey = Encoding.UTF8.GetString(
                Convert.FromBase64String(publicKeyBase64));

            var privateRsa = RSA.Create();
            RSA? publicRsa = null;

            try
            {
                privateRsa.ImportFromPem(privateKey);

                publicRsa = RSA.Create();
                publicRsa.ImportFromPem(publicKey);

                return new JwtKeyMaterial(
                    privateRsa,
                    publicRsa,
                    options.KeyId);
            }
            catch
            {
                privateRsa.Dispose();
                publicRsa?.Dispose();

                throw;
            }
        });
        return services;
    }
}