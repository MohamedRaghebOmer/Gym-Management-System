using GYM.Application.Abstractions.Services;
using GYM.Application.DTOs.Attendance;
using GYM.Domain.Entities;

namespace GYM.Application.ServicesInterfaces;

public interface IAttendanceService :
    IService<Attendance, AttendanceResponseDto, CreateAttendanceDto, AttendanceUpdateDto>
{
}