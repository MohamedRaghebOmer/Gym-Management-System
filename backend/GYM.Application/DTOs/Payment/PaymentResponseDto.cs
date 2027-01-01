using GYM.Application.Abstractions.DTOs;
using GYM.Domain.Enums;

namespace GYM.Application.DTOs.Payment;

public sealed record PaymentResponseDto(
    int Id,
    int SubscriptionId,
    decimal Amount,
    PaymentMethod PaymentMethod,
    DateTimeOffset PaymentDate,
    string? Notes,
    DateTimeOffset CreatedAt)
    : IResponseDto<Domain.Entities.Payment, PaymentResponseDto>
{
    public static PaymentResponseDto FromEntity(Domain.Entities.Payment entity)
    {
        return new PaymentResponseDto(
            entity.Id.Value,
            entity.SubscriptionId.Value,
            entity.Amount.Value,
            entity.PaymentMethod,
            entity.PaymentDate,
            entity.Notes,
            entity.CreatedAt);
    }
}