using GYM.Application.Abstractions.DTOs;

namespace GYM.Application.DTOs.Attendance;

public sealed record AttendanceResponseDto(
    int Id,
    int MemberId,
    DateTimeOffset CheckIn,
    DateTimeOffset? CheckOut,
    DateTimeOffset CreatedAt)
    : IResponseDto<Domain.Entities.Attendance, AttendanceResponseDto>
{
    public static AttendanceResponseDto FromEntity(Domain.Entities.Attendance entity)
    {
        return new AttendanceResponseDto(
            entity.Id.Value,
            entity.MemberId.Value,
            entity.CheckIn,
            entity.CheckOut,
            entity.CreatedAt);
    }
}