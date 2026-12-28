using GYM.Application.Abstractions.Services;
using GYM.Application.DTOs.Subscription;
using GYM.Domain.Entities;

namespace GYM.Application.ServicesInterfaces;

public interface ISubscriptionService :
    IService<Subscription, SubscriptionResponseDto, CreateSubscriptionDto, SubscriptionUpdateDto>
{
}