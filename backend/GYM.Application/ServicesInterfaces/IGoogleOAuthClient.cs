using GYM.Application.DTOs.Authentication;
using GYM.Domain.Shared;

namespace GYM.Application.ServicesInterfaces;

public interface IGoogleOAuthClient
{
    Task<Result<GoogleUserInfoDto>> ExchangeAuthorizationCodeAsync(
        string code,
        string redirectUri = "postmessage",
        CancellationToken cancellationToken = default);
}
