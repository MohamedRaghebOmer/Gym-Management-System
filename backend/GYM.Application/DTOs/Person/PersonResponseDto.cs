using GYM.Application.Abstractions.DTOs;

namespace GYM.Application.DTOs.Person;

public sealed record PersonResponseDto(
    int GymId,
    string Fullname,
    string Phone,
    string? Email,
    DateOnly DateOfBirth,
    byte Gender,
    string? Address,
    DateTimeOffset CreatedAt)
    : IResponseDto<Domain.Entities.Person, PersonResponseDto>
{
    public static PersonResponseDto FromEntity(Domain.Entities.Person entity)
    {
        return new PersonResponseDto(
            entity.GymId.Value,
            entity.FullName,
            entity.Phone.Value,
            entity.Email?.Value,
            entity.DateOfBirth.Value,
            (byte)entity.Gender,
            entity.Address,
            entity.CreatedAt);
    }
}