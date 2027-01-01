using GYM.Application.DTOs.Tokens;
using GYM.Domain.Entities;

namespace GYM.Application.ServicesInterfaces;

public interface ITokenService
{
    GeneratedAccessToken CreateAccessToken(User user);

    GeneratedRefreshToken CreateRefreshToken();
}