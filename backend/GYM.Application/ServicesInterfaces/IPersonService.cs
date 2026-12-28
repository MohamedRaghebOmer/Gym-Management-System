using GYM.Application.Abstractions.Services;
using GYM.Application.DTOs.Person;
using GYM.Domain.Entities;

namespace GYM.Application.ServicesInterfaces;

public interface IPersonService :
    IService<Person, PersonResponseDto, CreatePersonDto, UpdatePersonDto>
{
}