using GYM.Application.Abstractions.DTOs;
using GYM.Domain.Enums;

namespace GYM.Application.DTOs.Subscription;

public sealed record SubscriptionResponseDto(
    int Id,
    int MemberId,
    int MembershipPlanId,
    DateOnly StartDate,
    DateOnly EndDate,
    decimal Price,
    SubscriptionStatus Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt)
    : IResponseDto<Domain.Entities.Subscription, SubscriptionResponseDto>
{
    public static SubscriptionResponseDto FromEntity(Domain.Entities.Subscription entity)
    {
        return new SubscriptionResponseDto(
            entity.Id.Value,
            entity.MemberId.Value,
            entity.MembershipPlanId.Value,
            entity.StartDate,
            entity.EndDate,
            entity.Price.Value,
            entity.Status,
            entity.CreatedAt,
            entity.UpdatedAt);
    }
}