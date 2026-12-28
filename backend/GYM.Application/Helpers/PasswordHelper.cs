using GYM.Application.Errors;
using GYM.Domain.Shared;

namespace GYM.Application.Helpers;

internal static class PasswordHelper
{
    public const int MinimumLength = 15;
    public const int MaximumLength = 128;

    public static Error Validate(string? password)
    {
        if (string.IsNullOrEmpty(password))
            return ServiceErrors.Password.Required;

        var length = GetUnicodeLength(password);

        if (length < MinimumLength)
            return ServiceErrors.Password.TooShort;

        if (length > MaximumLength)
            return ServiceErrors.Password.TooLong;

        return Error.None;
    }

    private static int GetUnicodeLength(string value)
    {
        var length = 0;

        foreach (var rune in value.EnumerateRunes())
            length++;

        return length;
    }
}