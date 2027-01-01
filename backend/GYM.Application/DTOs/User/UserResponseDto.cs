using GYM.Application.Abstractions.DTOs;

namespace GYM.Application.DTOs.User;

public sealed record UserResponseDto(
    int Id,
    int PersonId,
    string Username,
    int RoleId,
    bool IsActive,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt)
    : IResponseDto<Domain.Entities.User, UserResponseDto>
{
    public static UserResponseDto FromEntity(Domain.Entities.User entity)
    {
        return new UserResponseDto(
            entity.Id.Value,
            entity.PersonId.Value,
            entity.Username.Value,
            entity.RoleId.Value,
            entity.IsActive,
            entity.CreatedAt,
            entity.UpdatedAt);
    }
}