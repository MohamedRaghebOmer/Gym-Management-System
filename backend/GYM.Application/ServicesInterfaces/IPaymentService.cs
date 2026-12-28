using GYM.Application.Abstractions.Services;
using GYM.Application.DTOs.Payment;
using GYM.Domain.Entities;

namespace GYM.Application.ServicesInterfaces;

public interface IPaymentService :
    IService<Payment, PaymentResponseDto, CreatePaymentDto, PaymentUpdateDto>
{
}