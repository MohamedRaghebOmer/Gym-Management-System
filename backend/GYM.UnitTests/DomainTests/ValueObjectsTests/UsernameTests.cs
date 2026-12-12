using FluentAssertions;
using GYM.Domain.Errors;
using GYM.Domain.Shared;
using GYM.Domain.ValueObjects;

namespace GYM.UnitTests.DomainTests.ValueObjectsTests;

public sealed class UsernameTests
{
    #region Create - Empty Validation

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    [InlineData("\t")]
    [InlineData("\r\n")]
    public void Create_NullOrWhiteSpace_ReturnsEmptyFailure(string? value)
    {
        var result = Username.Create(value!);

        AssertFailure(
            result,
            DomainErrors.ValueObjects.Username.Empty);
    }

    #endregion

    #region FromDatabase

    [Theory]
    [InlineData("john.doe")]
    [InlineData("john-doe")]
    [InlineData("john doe")]
    [InlineData("")]
    [InlineData("  ")]
    public void FromDatabase_InvalidUsername_CreatesInstanceWithoutValidation(
        string value)
    {
        var username = Username.FromDatabase(value);

        username.Should().NotBeNull();
        username.Value.Should().Be(value);
    }

    #endregion

    #region Helpers

    private static void AssertFailure(
        Result<Username> result,
        Error expectedError)
    {
        result.IsFailure.Should().BeTrue();

        result.Error.Code.Should().Be(expectedError.Code);
    }

    #endregion

    #region Create - Length Validation

    [Theory]
    [InlineData("ab")]
    [InlineData("a")]
    [InlineData(" a ")]
    public void Create_UsernameShorterThanMinLength_ReturnsTooShortFailure(
        string value)
    {
        var result = Username.Create(value);

        AssertFailure(
            result,
            DomainErrors.ValueObjects.Username.TooShort);
    }

    [Fact]
    public void Create_UsernameAtMinimumLength_ReturnsSuccess()
    {
        var value = new string('a', Username.MinLength);

        var result = Username.Create(value);

        result.IsSuccess.Should().BeTrue();
        result.Value.Value.Should().Be(value);
    }

    [Fact]
    public void Create_UsernameAtMaximumLength_ReturnsSuccess()
    {
        var value = new string('a', Username.MaxLength);

        var result = Username.Create(value);

        result.IsSuccess.Should().BeTrue();
        result.Value.Value.Should().Be(value);
    }

    [Fact]
    public void Create_UsernameLongerThanMaxLength_ReturnsTooLongFailure()
    {
        var value = new string('a', Username.MaxLength + 1);

        var result = Username.Create(value);

        AssertFailure(
            result,
            DomainErrors.ValueObjects.Username.TooLong);
    }

    [Fact]
    public void Create_UsernameWithWhitespaceAroundMaxLength_ReturnsSuccess()
    {
        var value = $" {new string('a', Username.MaxLength)} ";

        var result = Username.Create(value);

        result.IsSuccess.Should().BeTrue();
        result.Value.Value.Should().HaveLength(Username.MaxLength);
    }

    #endregion

    #region Create - Trimming

    [Theory]
    [InlineData(" john_doe ", "john_doe")]
    [InlineData("  john_doe", "john_doe")]
    [InlineData("john_doe  ", "john_doe")]
    [InlineData("\tjohn_doe\n", "john_doe")]
    public void Create_UsernameWithLeadingOrTrailingWhitespace_TrimsValue(
        string input,
        string expected)
    {
        var result = Username.Create(input);

        result.IsSuccess.Should().BeTrue();
        result.Value.Value.Should().Be(expected);
    }

    [Fact]
    public void Create_UsernameWithInternalWhitespace_ReturnsInvalidFormatFailure()
    {
        var result = Username.Create("john doe");

        AssertFailure(
            result,
            DomainErrors.ValueObjects.Username.InvalidFormat);
    }

    #endregion

    #region Create - Format Validation

    [Theory]
    [InlineData("abc")]
    [InlineData("ABC")]
    [InlineData("123")]
    [InlineData("___")]
    [InlineData("john_doe")]
    [InlineData("John_Doe_123")]
    [InlineData("a1B_2c")]
    public void Create_UsernameContainingOnlyAllowedCharacters_ReturnsSuccess(
        string value)
    {
        var result = Username.Create(value);

        result.IsSuccess.Should().BeTrue();
        result.Value.Value.Should().Be(value);
    }

    [Theory]
    [InlineData("john.doe")]
    [InlineData("john-doe")]
    [InlineData("john@doe")]
    [InlineData("john+doe")]
    [InlineData("john/doe")]
    [InlineData("john\\doe")]
    [InlineData("john doe")]
    [InlineData("abc!")]
    [InlineData("abc#")]
    [InlineData("abc$")]
    [InlineData("abc%")]
    [InlineData("abc&")]
    [InlineData("abc*")]
    [InlineData("محمود")]
    [InlineData("mohamedعلي")]
    [InlineData("éclair")]
    public void Create_UsernameContainingDisallowedCharacters_ReturnsInvalidFormatFailure(
        string value)
    {
        var result = Username.Create(value);

        AssertFailure(
            result,
            DomainErrors.ValueObjects.Username.InvalidFormat);
    }

    #endregion

    #region Create - Validation Order

    [Fact]
    public void Create_UsernameTooShortAndInvalidFormat_ReturnsTooShortFailure()
    {
        // Length validation happens before format validation.
        var result = Username.Create("a.");

        AssertFailure(
            result,
            DomainErrors.ValueObjects.Username.TooShort);
    }

    [Fact]
    public void Create_UsernameTooLongAndInvalidFormat_ReturnsTooLongFailure()
    {
        // Length validation happens before format validation.
        var value = new string('a', Username.MaxLength) + ".";

        var result = Username.Create(value);

        AssertFailure(
            result,
            DomainErrors.ValueObjects.Username.TooLong);
    }

    #endregion

    #region Equality

    [Fact]
    public void Equals_TwoUsernamesWithSameValue_ReturnsTrue()
    {
        var first = Username.Create("john_doe").Value;
        var second = Username.Create("john_doe").Value;

        first.Should().Be(second);
        first.GetHashCode().Should().Be(second.GetHashCode());
    }

    [Fact]
    public void Equals_TwoUsernamesWithDifferentValues_ReturnsFalse()
    {
        var first = Username.Create("john_doe").Value;
        var second = Username.Create("john_smith").Value;

        first.Should().NotBe(second);
    }

    [Fact]
    public void Equals_TwoUsernamesWithDifferentCasing_ReturnsFalse()
    {
        var first = Username.Create("John_Doe").Value;
        var second = Username.Create("john_doe").Value;

        first.Should().NotBe(second);
    }

    #endregion
}