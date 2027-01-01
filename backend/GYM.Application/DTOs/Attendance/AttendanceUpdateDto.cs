using System.ComponentModel.DataAnnotations;
using GYM.Application.Abstractions.DTOs;

namespace GYM.Application.DTOs.Attendance;

public sealed record AttendanceUpdateDto : IUpdateDto
{
    [Required]
    [DataType(DataType.DateTime, ErrorMessage = "CheckIn must be a valid date time.")]
    public required DateTimeOffset CheckIn { get; init; }

    [DataType(DataType.DateTime, ErrorMessage = "CheckOut must be a valid date time.")]
    public DateTimeOffset? CheckOut { get; init; }
}