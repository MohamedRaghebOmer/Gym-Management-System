using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using GYM.Application.Abstractions.Hashing;
using GYM.Application.DTOs.Tokens;
using GYM.Application.ServicesInterfaces;
using GYM.Domain.Entities;
using GYM.Infrastructure.Authentication.JWT;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;

namespace GYM.Infrastructure.Services.Auth;

public sealed class TokenService : ITokenService
{
    private readonly IRefreshTokenHasher _hasher;
    private readonly JwtKeyMaterial _keys;
    private readonly JwtOptions _options;
    private readonly TimeProvider _timeProvider;

    public TokenService(
        IOptions<JwtOptions> options,
        JwtKeyMaterial keys,
        TimeProvider timeProvider,
        IRefreshTokenHasher hasher)
    {
        _options = options.Value;
        _keys = keys;
        _timeProvider = timeProvider;
        _hasher = hasher;
    }

    // ==========================================
    // ACCESS TOKEN
    // ==========================================

    public GeneratedAccessToken CreateAccessToken(User user)
    {
        var now = _timeProvider.GetUtcNow();

        var expiresAt = now.AddMinutes(
            _options.AccessTokenMinutes
        );

        var claims = new List<Claim>
        {
            new(
                JwtRegisteredClaimNames.Sub,
                user.Id.ToString()
            ),

            // Add Username Claim
            new(
                JwtRegisteredClaimNames.UniqueName,
                user.Username.Value
            ),

            new(
                JwtRegisteredClaimNames.Email,
                user.Person.Email?.Value ?? string.Empty
            ),

            new(
                JwtRegisteredClaimNames.Jti,
                Guid.NewGuid().ToString("N")
            ),

            new(
                JwtRegisteredClaimNames.Iat,
                now.ToUnixTimeSeconds().ToString(
                    CultureInfo.InvariantCulture
                ),
                ClaimValueTypes.Integer64
            )
        };

        // Add user role to the access token.
        claims.Add(
            new Claim(
                ClaimTypes.Role,
                user.Role.Name
            )
        );

        var jwt = new JwtSecurityToken(
            _options.Issuer,
            _options.Audience,
            claims,
            now.UtcDateTime,
            expiresAt.UtcDateTime,
            _keys.SigningCredentials
        );

        var token = new JwtSecurityTokenHandler()
            .WriteToken(jwt);

        return new GeneratedAccessToken(
            token,
            expiresAt
        );
    }

    // ==========================================
    // REFRESH TOKEN
    // ==========================================

    public GeneratedRefreshToken CreateRefreshToken()
    {
        // Generate 64 cryptographically random bytes.
        var randomBytes = RandomNumberGenerator.GetBytes(64);

        // Convert bytes into a URL-safe string.
        var refreshToken = WebEncoders.Base64UrlEncode(
            randomBytes
        );

        // Hash the original token.
        var tokenHash = _hasher.Hash(refreshToken);

        var expiresAt = _timeProvider.GetUtcNow()
            .AddDays(_options.RefreshTokenDays);

        return new GeneratedRefreshToken(
            refreshToken,
            tokenHash,
            expiresAt
        );
    }
}