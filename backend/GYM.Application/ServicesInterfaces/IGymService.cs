using GYM.Application.Abstractions.Services;
using GYM.Application.DTOs.Gym;
using GYM.Domain.Entities;

namespace GYM.Application.ServicesInterfaces;

public interface IGymService :
    IService<Gym, GymResponseDto, CreateGymDto, UpdateGymDto>
{
}