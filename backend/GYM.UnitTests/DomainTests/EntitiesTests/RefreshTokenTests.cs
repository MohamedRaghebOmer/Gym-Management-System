using FluentAssertions;
using GYM.Domain.Entities;
using GYM.Domain.Errors;
using GYM.Domain.Shared;
using GYM.Domain.ValueObjects;

namespace GYM.UnitTests.DomainTests.EntitiesTests;

public sealed class RefreshTokenTests
{
    private static readonly Id UserId = Id.FromDatabase(5);

    // A fixed future expiry: 2027-01-01 00:00:00 UTC — always in the future relative to test execution
    private static readonly DateTime FutureExpiry = new(2027, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    // A fixed past expiry
    private static readonly DateTime PastExpiry = new(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    private static RefreshToken CreateValidEntity(DateTime expiresAt)
    {
        var result = RefreshToken.Create(UserId, "valid-token", expiresAt);
        result.IsSuccess.Should().BeTrue();
        return result.Value;
    }

    #region Create

    [Fact]
    public void Create_ValidData_ReturnsSuccessAndSetsProperties()
    {
        // Arrange
        var rawToken = "  my-secure-refresh-token  ";
        var beforeCreation = DateTime.UtcNow;

        // Act
        var result = RefreshToken.Create(UserId, rawToken, FutureExpiry);

        var afterCreation = DateTime.UtcNow;

        // Assert
        result.IsSuccess.Should().BeTrue();

        var entity = result.Value;
        entity.UserId.Should().Be(UserId);
        entity.TokenHash.Should().Be("my-secure-refresh-token"); // trimmed
        entity.ExpiresAt.Should().Be(FutureExpiry);
        entity.RevokedAt.Should().BeNull();
        entity.CreatedAt.Should()
            .BeOnOrAfter(beforeCreation)
            .And.BeOnOrBefore(afterCreation);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Create_RememberMe_PreservesValue(bool rememberMe)
    {
        var result = RefreshToken.Create(
            UserId,
            "valid-token",
            FutureExpiry,
            rememberMe);

        result.IsSuccess.Should().BeTrue();
        result.Value.RememberMe.Should().Be(rememberMe);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_TokenIsEmpty_ReturnsValidationFailure(string token)
    {
        // Act
        var result = RefreshToken.Create(UserId, token, FutureExpiry);

        // Assert
        result.IsFailure.Should().BeTrue();
        var validationErrors = result.Error.Should().BeOfType<ValidationErrors>().Subject;
        validationErrors.Errors.Should().ContainSingle()
            .Which.Should().Be(DomainErrors.Entities.RefreshToken.TokenHash.Empty);
    }

    [Fact]
    public void Create_TokenExceedsMaxLength_ReturnsValidationFailure()
    {
        // Arrange
        var longToken = new string('x', RefreshToken.Constants.TokenHashMaxLength + 1);

        // Act
        var result = RefreshToken.Create(UserId, longToken, FutureExpiry);

        // Assert
        result.IsFailure.Should().BeTrue();
        var validationErrors = result.Error.Should().BeOfType<ValidationErrors>().Subject;
        validationErrors.Errors.Should().ContainSingle()
            .Which.Should().Be(DomainErrors.Entities.RefreshToken.TokenHash.TooLong);
    }

    [Fact]
    public void Create_TokenAtMaxLength_ReturnsSuccess()
    {
        // Arrange
        var maxLengthToken = new string('x', RefreshToken.Constants.TokenHashMaxLength);

        // Act
        var result = RefreshToken.Create(UserId, maxLengthToken, FutureExpiry);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.TokenHash.Should().Be(maxLengthToken);
    }

    [Fact]
    public void Create_ExpiresAtIsDefault_ReturnsValidationFailure()
    {
        // Act
        var result = RefreshToken.Create(UserId, "some-token", default);

        // Assert
        result.IsFailure.Should().BeTrue();
        var validationErrors = result.Error.Should().BeOfType<ValidationErrors>().Subject;
        validationErrors.Errors.Should().ContainSingle()
            .Which.Should().Be(DomainErrors.Entities.RefreshToken.ExpiresAt.Required);
    }

    [Fact]
    public void Create_MultipleInvalidFields_ReturnsAllValidationErrors()
    {
        // Act
        var result = RefreshToken.Create(UserId, "", default);

        // Assert
        result.IsFailure.Should().BeTrue();
        var validationErrors = result.Error.Should().BeOfType<ValidationErrors>().Subject;
        validationErrors.Errors.Should().BeEquivalentTo(new[]
        {
            DomainErrors.Entities.RefreshToken.TokenHash.Empty,
            DomainErrors.Entities.RefreshToken.ExpiresAt.Required
        });
    }

    #endregion

    #region Revoke

    [Fact]
    public void Revoke_ActiveToken_SetsRevokedAtAndReturnsSuccess()
    {
        // Arrange
        var entity = CreateValidEntity(FutureExpiry);
        var beforeRevoke = DateTime.UtcNow;

        // Act
        var result = entity.Revoke();

        var afterRevoke = DateTime.UtcNow;

        // Assert
        result.IsSuccess.Should().BeTrue();
        entity.RevokedAt.Should().NotBeNull();
        entity.RevokedAt!.Value.Should()
            .BeOnOrAfter(beforeRevoke)
            .And.BeOnOrBefore(afterRevoke);
    }

    [Fact]
    public void Revoke_AlreadyRevokedToken_ReturnsFailure()
    {
        // Arrange
        var entity = CreateValidEntity(FutureExpiry);
        entity.Revoke();

        // Act
        var result = entity.Revoke();

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(DomainErrors.Entities.RefreshToken.AlreadyRevoked);
    }

    #endregion
}