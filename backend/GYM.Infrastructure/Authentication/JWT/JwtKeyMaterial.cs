using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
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

    public static JwtKeyMaterial Load(
        JwtOptions options,
        IConfiguration configuration)
    {
        var privateRsa = RSA.Create();
        RSA? publicRsa = null;

        try
        {
            var privateKeyBase64 = configuration["JWT:PRIVATE_KEY:BASE64"]
                                   ?? throw new InvalidOperationException(
                                       "JWT private key configuration is missing.");

            var publicKeyBase64 = configuration["JWT:PUBLIC:KEY:BASE64"]
                                  ?? throw new InvalidOperationException(
                                      "JWT public key configuration is missing.");

            var privateKeyBytes = Convert.FromBase64String(privateKeyBase64.Trim());
            var publicKeyBytes = Convert.FromBase64String(publicKeyBase64.Trim());

            ImportKey(privateRsa, privateKeyBytes, isPrivate: true);

            publicRsa = RSA.Create();
            ImportKey(publicRsa, publicKeyBytes, isPrivate: false);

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

    private static void ImportKey(RSA rsa, byte[] keyBytes, bool isPrivate)
    {
        var asText = Encoding.UTF8.GetString(keyBytes);
        if (asText.Contains("-----BEGIN", StringComparison.Ordinal))
        {
            rsa.ImportFromPem(asText);
            return;
        }

        if (isPrivate)
        {
            try
            {
                rsa.ImportPkcs8PrivateKey(keyBytes, out _);
            }
            catch (CryptographicException)
            {
                rsa.ImportRSAPrivateKey(keyBytes, out _);
            }
        }
        else
        {
            try
            {
                rsa.ImportSubjectPublicKeyInfo(keyBytes, out _);
            }
            catch (CryptographicException)
            {
                rsa.ImportRSAPublicKey(keyBytes, out _);
            }
        }
    }
}