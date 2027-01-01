using FluentAssertions;
using GYM.Domain.Entities;
using GYM.Domain.Errors;
using GYM.Domain.ValueObjects;

namespace GYM.UnitTests.DomainTests.EntitiesTests;

public sealed class UserTests
{
    [Fact]
    public void Create_ValidData_ReturnsUserWithExpectedState()
    {
        var personId = Id.Create(5).Value;
        var username = Username.Create("john_doe").Value;
        var roleId = Id.Create(2).Value;

        var result = User.Create(
            personId,
            username,
            "hashed-password",
            roleId);

        result.IsSuccess.Should().BeTrue();

        result.Value.PersonId.Should().Be(personId);
        result.Value.RoleId.Should().Be(roleId);
        result.Value.Username.Value.Should().Be("john_doe");
        result.Value.PasswordHash.Should().Be("hashed-password");
        result.Value.IsActive.Should().BeTrue();

        result.Value.CreatedAt.Should().BeCloseTo(
            DateTimeOffset.UtcNow,
            TimeSpan.FromSeconds(5));

        result.Value.UpdatedAt.Should().BeNull();
    }

    [Fact]
    public void Update_ValidData_UpdatesAllowedFieldsAndSetsUpdatedAt()
    {
        var user = User.Create(
            Id.Create(5).Value,
            Username.Create("old_user").Value,
            "old-hash",
            Id.Create(2).Value).Value;

        var createdAt = user.CreatedAt;

        var result = user.Update(
            Username.Create("new_user").Value,
            "new-hash",
            false);

        result.IsSuccess.Should().BeTrue();

        user.Username.Value.Should().Be("new_user");
        user.PasswordHash.Should().Be("new-hash");
        user.IsActive.Should().BeFalse();

        user.CreatedAt.Should().Be(createdAt);
        user.UpdatedAt.Should().NotBeNull();

        user.UpdatedAt.Should().BeCloseTo(
            DateTimeOffset.UtcNow,
            TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Update_EmptyPasswordHash_ReturnsFailureWithoutChangingEntity()
    {
        var user = User.Create(
            Id.Create(5).Value,
            Username.Create("old_user").Value,
            "old-hash",
            Id.Create(2).Value).Value;

        var originalUsername = user.Username;
        var originalPasswordHash = user.PasswordHash;
        var originalIsActive = user.IsActive;
        var originalUpdatedAt = user.UpdatedAt;

        var result = user.Update(
            Username.Create("new_user").Value,
            string.Empty,
            false);

        result.IsFailure.Should().BeTrue();

        result.Error.Code.Should().Be(
            DomainErrors.Entities.User.Password.Empty.Code);

        user.Username.Should().Be(originalUsername);
        user.PasswordHash.Should().Be(originalPasswordHash);
        user.IsActive.Should().Be(originalIsActive);
        user.UpdatedAt.Should().Be(originalUpdatedAt);
    }
}