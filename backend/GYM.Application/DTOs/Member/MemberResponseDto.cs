using GYM.Application.Abstractions;

namespace GYM.Application.DTOs.Member;

public sealed record MemberResponseDto(
    int Id,
    int PersonId,
    int? TrainerId,
    string? EmergencyContactName,
    string? EmergencyContactPhone,
    DateTimeOffset JoinDate,
    bool IsActive,
    string? Notes,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt)
    : IResponseDto<Domain.Entities.Member, MemberResponseDto>
{
    public static MemberResponseDto FromEntity(Domain.Entities.Member entity)
    {
        return new MemberResponseDto(
            entity.Id.Value,
            entity.PersonId.Value,
            entity.TrainerId?.Value,
            entity.EmergencyContactName,
            entity.EmergencyContactPhone,
            entity.JoinDate,
            entity.IsActive,
            entity.Notes,
            entity.CreatedAt,
            entity.UpdatedAt);
    }
}