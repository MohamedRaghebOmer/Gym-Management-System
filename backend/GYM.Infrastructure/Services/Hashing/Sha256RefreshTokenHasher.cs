using System.Security.Cryptography;
using System.Text;
using GYM.Application.Abstractions.Hashing;

namespace GYM.Infrastructure.Services.Hashing;

public sealed class Sha256RefreshTokenHasher :
    IRefreshTokenHasher,
    IEmailVerificationTokenHasher
{
    public string Hash(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);

        var hash = SHA256.HashData(
            Encoding.UTF8.GetBytes(value));

        return Convert.ToBase64String(hash);
    }

    public bool Verify(string value, string hash)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        ArgumentException.ThrowIfNullOrWhiteSpace(hash);

        var computedHash = SHA256.HashData(
            Encoding.UTF8.GetBytes(value));

        byte[] storedHash;

        try
        {
            storedHash = Convert.FromBase64String(hash);
        }
        catch (FormatException)
        {
            return false;
        }

        return CryptographicOperations.FixedTimeEquals(
            computedHash,
            storedHash);
    }
}