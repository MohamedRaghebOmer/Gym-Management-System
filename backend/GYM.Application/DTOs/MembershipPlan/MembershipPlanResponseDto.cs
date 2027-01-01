using GYM.Application.Abstractions.DTOs;

namespace GYM.Application.DTOs.MembershipPlan;

public sealed record MembershipPlanResponseDto(
    int Id,
    int GymId,
    string Name,
    int DurationInDays,
    decimal Price,
    string? Description,
    bool IsActive,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt)
    : IResponseDto<Domain.Entities.MembershipPlan, MembershipPlanResponseDto>
{
    public static MembershipPlanResponseDto FromEntity(Domain.Entities.MembershipPlan entity)
    {
        return new MembershipPlanResponseDto(
            entity.Id.Value,
            entity.GymId.Value,
            entity.Name,
            entity.DurationInDays,
            entity.Price.Value,
            entity.Description,
            entity.IsActive,
            entity.CreatedAt,
            entity.UpdatedAt);
    }
}