using System.Security.Cryptography;
using System.Text;
using GYM.Infrastructure.Authentication.JWT;
using Microsoft.Extensions.Options;

namespace GYM.API.Extensions;

public static class JwtOptionsExtensions
{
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