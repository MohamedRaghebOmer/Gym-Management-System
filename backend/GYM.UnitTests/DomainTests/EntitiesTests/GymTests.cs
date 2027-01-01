using FluentAssertions;
using GYM.Domain.Entities;
using GYM.Domain.Errors;
using GYM.Domain.Shared;

namespace GYM.UnitTests.DomainTests.EntitiesTests;

public sealed class GymTests
{
    [Fact]
    public void Create_ValidName_ReturnsGym()
    {
        var result = Gym.Create("  My Gym  ");

        result.IsSuccess.Should().BeTrue();
        result.Value.Name.Should().Be("My Gym");
        result.Value.CreatedAt.Should().NotBe(default);
    }

    [Fact]
    public void Create_NameTooShort_ReturnsValidationFailure()
    {
        var result = Gym.Create("A");

        result.IsFailure.Should().BeTrue();
        result.Error.Should().BeOfType<ValidationErrors>();
        var validation = result.Error.Should().BeOfType<ValidationErrors>().Subject;
        validation.Errors.Should().ContainSingle(e => e.Code == DomainErrors.Entities.Gym.Name.TooShort.Code);
    }

    [Theory]
    [InlineData("Gym", "Updated Gym")]
    [InlineData("Fitness Center", "Updated Fitness Center")]
    [InlineData(null, null)]
    [InlineData("Power Gym", null)]
    public void Update_ValidName_UpdatesNameAndUpdatedAt(
        string? name,
        string? updatedName)
    {
        var gym = Gym.Create(name).Value;

        var result = gym.Update(updatedName);

        result.IsSuccess.Should().BeTrue();
        gym.Name.Should().Be(updatedName);
        gym.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void Update_WhenNameIsWhiteSpaces_ShouldBeUpdatedToNull()
    {
        var gym = Gym.Create("My Gym").Value;

        var result = gym.Update("   ");

        result.IsSuccess.Should().BeTrue();
        gym.Name.Should().BeNull();
    }

    [Fact]
    public void Create_WhenNameIsWhiteSpaces_ShouldBeCreatedToNull()
    {
        var result = Gym.Create("   ");
        result.IsSuccess.Should().BeTrue();
        result.Value.Name.Should().BeNull();
    }
}