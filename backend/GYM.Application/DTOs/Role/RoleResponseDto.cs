using GYM.Application.Abstractions.DTOs;

namespace GYM.Application.DTOs.Role;

public sealed record RoleResponseDto(
    int Id,
    string Name,
    string? Description,
    DateTimeOffset CreatedAt)
    : IResponseDto<Domain.Entities.Role, RoleResponseDto>
{
    public static RoleResponseDto FromEntity(Domain.Entities.Role entity)
    {
        return new RoleResponseDto(
            entity.Id.Value,
            entity.Name,
            entity.Description,
            entity.CreatedAt);
    }
}