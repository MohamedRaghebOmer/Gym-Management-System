using System.ComponentModel.DataAnnotations;
using GYM.Application.Abstractions.DTOs;

namespace GYM.Application.DTOs.Attendance;

public sealed record CreateAttendanceDto : ICreateDto
{
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "MemberId must be a positive integer.")]
    public required int MemberId { get; init; }

    [Required]
    [DataType(DataType.DateTime, ErrorMessage = "CheckIn must be a valid date time.")]
    public required DateTimeOffset CheckIn { get; init; }

    [DataType(DataType.DateTime, ErrorMessage = "CheckOut must be a valid date time.")]
    public DateTimeOffset? CheckOut { get; init; }
}