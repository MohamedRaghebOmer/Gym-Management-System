using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace GYM.Infrastructure.Authentication.JWT;

public sealed class JwtKeyMaterial : IDisposable
{
    private readonly RSA _privateRsa;
    private readonly RSA _publicRsa;

    public JwtKeyMaterial(
        RSA privateRsa,
        RSA publicRsa,
        string keyId)
    {
        _privateRsa = privateRsa;
        _publicRsa = publicRsa;

        var signingKey = new RsaSecurityKey(_privateRsa)
        {
            KeyId = keyId
        };

        ValidationKey = new RsaSecurityKey(_publicRsa)
        {
            KeyId = keyId
        };

        SigningCredentials = new SigningCredentials(
            signingKey,
            SecurityAlgorithms.RsaSha256
        );
    }

    public SigningCredentials SigningCredentials { get; }

    public SecurityKey ValidationKey { get; }

    public void Dispose()
    {
        _privateRsa.Dispose();
        _publicRsa.Dispose();
    }

    public static JwtKeyMaterial Load(JwtOptions options)
    {
        var privateRsa = RSA.Create();
        RSA? publicRsa = null;

        try
        {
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

            privateRsa.ImportFromPem(privateKey);

            publicRsa = RSA.Create();
            publicRsa.ImportFromPem(publicKey);

            return new JwtKeyMaterial(
                privateRsa,
                publicRsa,
                options.KeyId
            );
        }
        catch
        {
            privateRsa.Dispose();
            publicRsa?.Dispose();

            throw;
        }
    }
}