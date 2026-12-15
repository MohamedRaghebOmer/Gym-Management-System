using FluentAssertions;
using GYM.Domain.Entities;
using GYM.Domain.Shared;
using GYM.Domain.ValueObjects;

namespace GYM.UnitTests.DomainTests.EntitiesTests;

public sealed class WorkoutPlanTests
{
    private static readonly Id GymId = Id.FromDatabase(30);
    private static readonly Id MemberId = Id.FromDatabase(10);
    private static readonly Id TrainerId = Id.FromDatabase(20);

    private static readonly DateOnly StartDate = new(2026, 11, 7);
    private static readonly DateOnly EndDate = new(2026, 12, 7);

    #region Helpers

    private static WorkoutPlan CreateValidWorkoutPlan()
    {
        var result = WorkoutPlan.Create(
            GymId,
            MemberId,
            TrainerId,
            "Strength Program",
            "Build strength and endurance.",
            StartDate,
            EndDate);

        result.IsFailure.Should().BeFalse();

        return result.Value;
    }

    #endregion

    #region Create

    [Fact]
    public void Create_ShouldCreateWorkoutPlan_WhenDataIsValid()
    {
        // Arrange
        var name = "  Strength Program  ";
        var description = "  Build strength and endurance.  ";

        var beforeCreation = DateTimeOffset.UtcNow;

        // Act
        var result = WorkoutPlan.Create(
            GymId,
            MemberId,
            TrainerId,
            name,
            description,
            StartDate,
            EndDate);

        var afterCreation = DateTimeOffset.UtcNow;

        // Assert
        result.IsSuccess.Should().BeTrue();

        var workoutPlan = result.Value;

        workoutPlan.GymId.Should().Be(GymId);
        workoutPlan.MemberId.Should().Be(MemberId);
        workoutPlan.TrainerId.Should().Be(TrainerId);

        workoutPlan.Name.Should().Be("Strength Program");
        workoutPlan.Description.Should().Be("Build strength and endurance.");

        workoutPlan.StartDate.Should().Be(StartDate);
        workoutPlan.EndDate.Should().Be(EndDate);

        workoutPlan.IsActive.Should().BeTrue();

        workoutPlan.CreatedAt.Should()
            .BeOnOrAfter(beforeCreation)
            .And.BeOnOrBefore(afterCreation);

        workoutPlan.UpdatedAt.Should().BeNull();
    }

    [Fact]
    public void Create_ShouldSucceed_WhenDescriptionIsNull()
    {
        // Act
        var result = WorkoutPlan.Create(
            GymId,
            MemberId,
            TrainerId,
            "Strength Program",
            null,
            StartDate,
            EndDate);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Description.Should().BeNull();
    }

    [Fact]
    public void Create_ShouldSucceed_WhenDescriptionContainsOnlyWhitespace()
    {
        // Act
        var result = WorkoutPlan.Create(
            GymId,
            MemberId,
            TrainerId,
            "Strength Program",
            "   ",
            StartDate,
            EndDate);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Description.Should().BeEmpty();
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void Create_ShouldFail_WhenNameIsEmptyOrWhitespace(string name)
    {
        // Act
        var result = WorkoutPlan.Create(
            GymId,
            MemberId,
            TrainerId,
            name,
            null,
            StartDate,
            EndDate);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().BeOfType<ValidationErrors>();
    }

    [Fact]
    public void Create_ShouldFail_WhenNameExceedsMaxLength()
    {
        // Arrange
        var name = new string('A', WorkoutPlan.Constants.NameMaxLength + 1);

        // Act
        var result = WorkoutPlan.Create(
            GymId,
            MemberId,
            TrainerId,
            name,
            null,
            StartDate,
            EndDate);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().BeOfType<ValidationErrors>();
    }

    [Fact]
    public void Create_ShouldSucceed_WhenNameEqualsMaxLength()
    {
        // Arrange
        var name = new string('A', WorkoutPlan.Constants.NameMaxLength);

        // Act
        var result = WorkoutPlan.Create(
            GymId,
            MemberId,
            TrainerId,
            name,
            null,
            StartDate,
            EndDate);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Name.Should().HaveLength(WorkoutPlan.Constants.NameMaxLength);
    }

    [Fact]
    public void Create_ShouldFail_WhenDescriptionExceedsMaxLength()
    {
        // Arrange
        var description = new string(
            'A',
            WorkoutPlan.Constants.DescriptionMaxLength + 1);

        // Act
        var result = WorkoutPlan.Create(
            GymId,
            MemberId,
            TrainerId,
            "Strength Program",
            description,
            StartDate,
            EndDate);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().BeOfType<ValidationErrors>();
    }

    [Fact]
    public void Create_ShouldSucceed_WhenDescriptionEqualsMaxLength()
    {
        // Arrange
        var description = new string(
            'A',
            WorkoutPlan.Constants.DescriptionMaxLength);

        // Act
        var result = WorkoutPlan.Create(
            GymId,
            MemberId,
            TrainerId,
            "Strength Program",
            description,
            StartDate,
            EndDate);

        // Assert
        result.IsSuccess.Should().BeTrue();

        result.Value.Description.Should()
            .HaveLength(WorkoutPlan.Constants.DescriptionMaxLength);
    }

    [Fact]
    public void Create_ShouldFail_WhenStartDateIsDefault()
    {
        // Act
        var result = WorkoutPlan.Create(
            GymId,
            MemberId,
            TrainerId,
            "Strength Program",
            null,
            default,
            EndDate);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().BeOfType<ValidationErrors>();
    }

    [Fact]
    public void Create_ShouldFail_WhenEndDateIsBeforeStartDate()
    {
        // Arrange
        var endDate = StartDate.AddDays(-1);

        // Act
        var result = WorkoutPlan.Create(
            GymId,
            MemberId,
            TrainerId,
            "Strength Program",
            null,
            StartDate,
            endDate);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().BeOfType<ValidationErrors>();
    }

    [Fact]
    public void Create_ShouldSucceed_WhenEndDateEqualsStartDate()
    {
        // Act
        var result = WorkoutPlan.Create(
            GymId,
            MemberId,
            TrainerId,
            "Strength Program",
            null,
            StartDate,
            StartDate);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.EndDate.Should().Be(StartDate);
    }

    [Fact]
    public void Create_ShouldSucceed_WhenEndDateIsNull()
    {
        // Act
        var result = WorkoutPlan.Create(
            GymId,
            MemberId,
            TrainerId,
            "Strength Program",
            null,
            StartDate,
            null);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.EndDate.Should().BeNull();
    }

    #endregion

    #region Update

    [Fact]
    public void Update_ShouldUpdateWorkoutPlan_WhenDataIsValid()
    {
        // Arrange
        var workoutPlan = CreateValidWorkoutPlan();

        var newName = "  Advanced Strength Program  ";
        var newDescription = "  Updated workout description.  ";

        var newStartDate = StartDate.AddDays(5);
        var newEndDate = EndDate.AddDays(5);

        var beforeUpdate = DateTimeOffset.UtcNow;

        // Act
        var result = workoutPlan.Update(
            newName,
            newDescription,
            newStartDate,
            newEndDate,
            false);

        var afterUpdate = DateTimeOffset.UtcNow;

        // Assert
        result.IsSuccess.Should().BeTrue();

        workoutPlan.Name.Should().Be("Advanced Strength Program");
        workoutPlan.Description.Should().Be("Updated workout description.");

        workoutPlan.StartDate.Should().Be(newStartDate);
        workoutPlan.EndDate.Should().Be(newEndDate);

        workoutPlan.IsActive.Should().BeFalse();

        workoutPlan.UpdatedAt.Should().NotBeNull();

        workoutPlan.UpdatedAt!.Value.Should()
            .BeOnOrAfter(beforeUpdate)
            .And.BeOnOrBefore(afterUpdate);
    }

    [Fact]
    public void Update_ShouldPreserveIds_WhenDataIsValid()
    {
        // Arrange
        var workoutPlan = CreateValidWorkoutPlan();

        // Act
        var result = workoutPlan.Update(
            "Updated Program",
            "Updated description.",
            StartDate,
            EndDate,
            false);

        // Assert
        result.IsSuccess.Should().BeTrue();

        workoutPlan.GymId.Should().Be(GymId);
        workoutPlan.MemberId.Should().Be(MemberId);
        workoutPlan.TrainerId.Should().Be(TrainerId);
    }

    [Fact]
    public void Update_ShouldTrimNameAndDescription_WhenDataIsValid()
    {
        // Arrange
        var workoutPlan = CreateValidWorkoutPlan();

        // Act
        var result = workoutPlan.Update(
            "  Updated Program  ",
            "  Updated description.  ",
            StartDate,
            EndDate,
            true);

        // Assert
        result.IsSuccess.Should().BeTrue();

        workoutPlan.Name.Should().Be("Updated Program");
        workoutPlan.Description.Should().Be("Updated description.");
    }

    [Fact]
    public void Update_ShouldSetDescriptionToNull_WhenDescriptionIsNull()
    {
        // Arrange
        var workoutPlan = CreateValidWorkoutPlan();

        // Act
        var result = workoutPlan.Update(
            "Updated Program",
            null,
            StartDate,
            EndDate,
            true);

        // Assert
        result.IsSuccess.Should().BeTrue();
        workoutPlan.Description.Should().BeNull();
    }

    [Fact]
    public void Update_ShouldFailAndPreserveExistingData_WhenDataIsInvalid()
    {
        // Arrange
        var workoutPlan = CreateValidWorkoutPlan();

        var originalGymId = workoutPlan.GymId;
        var originalMemberId = workoutPlan.MemberId;
        var originalTrainerId = workoutPlan.TrainerId;

        var originalName = workoutPlan.Name;
        var originalDescription = workoutPlan.Description;
        var originalStartDate = workoutPlan.StartDate;
        var originalEndDate = workoutPlan.EndDate;
        var originalIsActive = workoutPlan.IsActive;
        var originalUpdatedAt = workoutPlan.UpdatedAt;

        // Act
        var result = workoutPlan.Update(
            new string('A', WorkoutPlan.Constants.NameMaxLength + 1),
            "Updated description",
            StartDate.AddDays(5),
            EndDate.AddDays(5),
            false);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().BeOfType<ValidationErrors>();

        workoutPlan.GymId.Should().Be(originalGymId);
        workoutPlan.MemberId.Should().Be(originalMemberId);
        workoutPlan.TrainerId.Should().Be(originalTrainerId);

        workoutPlan.Name.Should().Be(originalName);
        workoutPlan.Description.Should().Be(originalDescription);
        workoutPlan.StartDate.Should().Be(originalStartDate);
        workoutPlan.EndDate.Should().Be(originalEndDate);
        workoutPlan.IsActive.Should().Be(originalIsActive);
        workoutPlan.UpdatedAt.Should().Be(originalUpdatedAt);
    }

    [Fact]
    public void Update_ShouldFail_WhenNameIsEmpty()
    {
        // Arrange
        var workoutPlan = CreateValidWorkoutPlan();

        // Act
        var result = workoutPlan.Update(
            "",
            "Updated description",
            StartDate,
            EndDate,
            false);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().BeOfType<ValidationErrors>();
    }

    [Fact]
    public void Update_ShouldFail_WhenNameExceedsMaxLength()
    {
        // Arrange
        var workoutPlan = CreateValidWorkoutPlan();

        var name = new string('A', WorkoutPlan.Constants.NameMaxLength + 1);

        // Act
        var result = workoutPlan.Update(
            name,
            "Updated description",
            StartDate,
            EndDate,
            false);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().BeOfType<ValidationErrors>();
    }

    [Fact]
    public void Update_ShouldFail_WhenDescriptionExceedsMaxLength()
    {
        // Arrange
        var workoutPlan = CreateValidWorkoutPlan();

        var description = new string(
            'A',
            WorkoutPlan.Constants.DescriptionMaxLength + 1);

        // Act
        var result = workoutPlan.Update(
            "Updated Program",
            description,
            StartDate,
            EndDate,
            false);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().BeOfType<ValidationErrors>();
    }

    [Fact]
    public void Update_ShouldFail_WhenStartDateIsDefault()
    {
        // Arrange
        var workoutPlan = CreateValidWorkoutPlan();

        // Act
        var result = workoutPlan.Update(
            "Updated Program",
            null,
            default,
            null,
            false);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().BeOfType<ValidationErrors>();
    }

    [Fact]
    public void Update_ShouldFail_WhenEndDateIsBeforeStartDate()
    {
        // Arrange
        var workoutPlan = CreateValidWorkoutPlan();

        // Act
        var result = workoutPlan.Update(
            "Updated Program",
            null,
            StartDate,
            StartDate.AddDays(-1),
            true);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().BeOfType<ValidationErrors>();
    }

    [Fact]
    public void Update_ShouldAllowEndDateEqualToStartDate()
    {
        // Arrange
        var workoutPlan = CreateValidWorkoutPlan();

        // Act
        var result = workoutPlan.Update(
            "Updated Program",
            null,
            StartDate,
            StartDate,
            true);

        // Assert
        result.IsSuccess.Should().BeTrue();
        workoutPlan.EndDate.Should().Be(StartDate);
    }

    [Fact]
    public void Update_ShouldAllowNullEndDate()
    {
        // Arrange
        var workoutPlan = CreateValidWorkoutPlan();

        // Act
        var result = workoutPlan.Update(
            "Updated Program",
            null,
            StartDate,
            null,
            true);

        // Assert
        result.IsSuccess.Should().BeTrue();

        workoutPlan.EndDate.Should().BeNull();
        workoutPlan.Description.Should().BeNull();
    }

    #endregion
}