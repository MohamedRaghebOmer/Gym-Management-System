using System.Linq.Expressions;
using FluentAssertions;
using GYM.Application.DTOs.WorkoutPlan;
using GYM.Application.Errors;
using GYM.Application.Services;
using GYM.Domain.Abstractions;
using GYM.Domain.Entities;
using GYM.Domain.Repositories;
using GYM.Domain.Shared;
using GYM.Domain.ValueObjects;
using Microsoft.Extensions.Logging;
using Moq;

namespace GYM.UnitTests.ApplicationTests.ServicesTests;

public sealed class WorkoutPlanServiceTests
{
    private static readonly Id GymId = Id.FromDatabase(30);
    private static readonly Id MemberId = Id.FromDatabase(10);
    private static readonly Id TrainerId = Id.FromDatabase(20);

    private static readonly DateOnly StartDate = new(2026, 11, 7);
    private static readonly DateOnly EndDate = new(2026, 12, 7);

    private readonly Mock<ILogger<WorkoutPlanService>> _loggerMock = new();
    private readonly Mock<IGymRepository> _gymRepoMock = new();
    private readonly Mock<IWorkoutPlanRepository> _repoMock = new();
    private readonly Mock<IMemberRepository> _memberRepoMock = new();
    private readonly Mock<ITrainerRepository> _trainerRepoMock = new();
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();

    private readonly WorkoutPlanService _sut;

    public WorkoutPlanServiceTests()
    {
        _sut = new WorkoutPlanService(
            _gymRepoMock.Object,
            _repoMock.Object,
            _memberRepoMock.Object,
            _trainerRepoMock.Object,
            _unitOfWorkMock.Object,
            _loggerMock.Object);
    }

    #region CreateAsync

    [Fact]
    public async Task CreateAsync_ShouldFail_WhenIdsAreInvalid()
    {
        // Arrange
        var dto = CreateValidCreateDto() with
        {
            MemberId = 0,
            TrainerId = -1
        };

        // Act
        var result = await _sut.CreateAsync(0, dto);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().BeOfType<ValidationErrors>();

        var validationErrors = (ValidationErrors)result.Error;
        validationErrors.Errors.Should().HaveCount(3);

        _gymRepoMock.Verify(
            x => x.ExistsAsync(
                It.IsAny<Id>(),
                It.IsAny<CancellationToken>()),
            Times.Never);

        _memberRepoMock.Verify(
            x => x.GetByIdAsync(
                It.IsAny<Id>(),
                It.IsAny<CancellationToken>(),
                It.IsAny<Expression<Func<Member, object>>[]>()),
            Times.Never);

        _trainerRepoMock.Verify(
            x => x.GetByIdAsync(
                It.IsAny<Id>(),
                It.IsAny<CancellationToken>(),
                It.IsAny<Expression<Func<Trainer, object>>[]>()),
            Times.Never);

        _repoMock.Verify(
            x => x.Add(It.IsAny<WorkoutPlan>()),
            Times.Never);

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateAsync_ShouldReturnValidationErrors_WhenGymDoesNotExist()
    {
        // Arrange
        var dto = CreateValidCreateDto();

        _gymRepoMock
            .Setup(x => x.ExistsAsync(
                It.Is<Id>(id => id.Value == GymId.Value),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        SetupMemberNotFound();
        SetupTrainerNotFound();

        // Act
        var result = await _sut.CreateAsync(GymId.Value, dto);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().BeOfType<ValidationErrors>();

        var validationErrors = (ValidationErrors)result.Error;

        validationErrors.Errors.Should().Contain(ServiceErrors.Gym.NotFound);
        validationErrors.Errors.Should().Contain(ServiceErrors.Member.NotFound);
        validationErrors.Errors.Should().Contain(ServiceErrors.Trainer.NotFound);

        _repoMock.Verify(
            x => x.Add(It.IsAny<WorkoutPlan>()),
            Times.Never);

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateAsync_ShouldReturnValidationErrors_WhenMemberAndTrainerDoNotExist()
    {
        // Arrange
        var dto = CreateValidCreateDto();

        SetupGymExists();
        SetupMemberNotFound();
        SetupTrainerNotFound();

        // Act
        var result = await _sut.CreateAsync(GymId.Value, dto);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().BeOfType<ValidationErrors>();

        var validationErrors = (ValidationErrors)result.Error;

        validationErrors.Errors.Should().Contain(ServiceErrors.Member.NotFound);
        validationErrors.Errors.Should().Contain(ServiceErrors.Trainer.NotFound);

        _repoMock.Verify(
            x => x.Add(It.IsAny<WorkoutPlan>()),
            Times.Never);

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateAsync_ShouldReturnUnexpected_WhenGymRepositoryThrows()
    {
        // Arrange
        var dto = CreateValidCreateDto();

        _gymRepoMock
            .Setup(x => x.ExistsAsync(
                It.IsAny<Id>(),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _sut.CreateAsync(GymId.Value, dto);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(ServiceErrors.Common.Unexpected);

        _repoMock.Verify(
            x => x.Add(It.IsAny<WorkoutPlan>()),
            Times.Never);

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateAsync_ShouldReturnUnexpected_WhenMemberRepositoryThrows()
    {
        // Arrange
        var dto = CreateValidCreateDto();

        SetupGymExists();

        _memberRepoMock
            .Setup(x => x.GetByIdAsync(
                It.IsAny<Id>(),
                It.IsAny<CancellationToken>(),
                It.IsAny<Expression<Func<Member, object>>[]>()))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _sut.CreateAsync(GymId.Value, dto);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(ServiceErrors.Common.Unexpected);

        _repoMock.Verify(
            x => x.Add(It.IsAny<WorkoutPlan>()),
            Times.Never);

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateAsync_ShouldReturnUnexpected_WhenTrainerRepositoryThrows()
    {
        // Arrange
        var dto = CreateValidCreateDto();

        SetupGymExists();
        SetupMemberNotFound();

        _trainerRepoMock
            .Setup(x => x.GetByIdAsync(
                It.IsAny<Id>(),
                It.IsAny<CancellationToken>(),
                It.IsAny<Expression<Func<Trainer, object>>[]>()))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _sut.CreateAsync(GymId.Value, dto);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(ServiceErrors.Common.Unexpected);

        _repoMock.Verify(
            x => x.Add(It.IsAny<WorkoutPlan>()),
            Times.Never);

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    #endregion

    #region GetByIdAsync

    [Fact]
    public async Task GetByIdAsync_ShouldFail_WhenIdIsInvalid()
    {
        // Act
        var result = await _sut.GetByIdAsync(0);

        // Assert
        result.IsFailure.Should().BeTrue();

        _repoMock.Verify(
            x => x.GetByIdAsync(
                It.IsAny<Id>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNotFound_WhenWorkoutPlanDoesNotExist()
    {
        // Arrange
        const int id = 100;

        _repoMock
            .Setup(x => x.GetByIdAsync(
                It.Is<Id>(i => i.Value == id),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((WorkoutPlan?)null);

        // Act
        var result = await _sut.GetByIdAsync(id);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(ServiceErrors.Common.NotFound);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnWorkoutPlan_WhenItExists()
    {
        // Arrange
        const int id = 100;
        var workoutPlan = CreateValidWorkoutPlan();

        _repoMock
            .Setup(x => x.GetByIdAsync(
                It.Is<Id>(i => i.Value == id),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(workoutPlan);

        // Act
        var result = await _sut.GetByIdAsync(id);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();

        _repoMock.Verify(
            x => x.GetByIdAsync(
                It.Is<Id>(i => i.Value == id),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnUnexpected_WhenRepositoryThrows()
    {
        // Arrange
        const int id = 100;

        _repoMock
            .Setup(x => x.GetByIdAsync(
                It.IsAny<Id>(),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _sut.GetByIdAsync(id);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(ServiceErrors.Common.Unexpected);
    }

    #endregion

    #region GetAllAsync

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllWorkoutPlans()
    {
        // Arrange
        var workoutPlans = new List<WorkoutPlan>
        {
            CreateValidWorkoutPlan(),
            CreateValidWorkoutPlan()
        };

        _repoMock
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(workoutPlans);

        // Act
        var result = await _sut.GetAllAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(2);

        _repoMock.Verify(
            x => x.GetAllAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnEmptyList_WhenNoWorkoutPlansExist()
    {
        // Arrange
        _repoMock
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<WorkoutPlan>());

        // Act
        var result = await _sut.GetAllAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnUnexpected_WhenRepositoryThrows()
    {
        // Arrange
        _repoMock
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _sut.GetAllAsync();

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(ServiceErrors.Common.Unexpected);
    }

    #endregion

    #region ExistsAsync

    [Fact]
    public async Task ExistsAsync_ShouldFail_WhenIdIsInvalid()
    {
        // Act
        var result = await _sut.ExistsAsync(0);

        // Assert
        result.IsFailure.Should().BeTrue();

        _repoMock.Verify(
            x => x.ExistsAsync(
                It.IsAny<Id>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ExistsAsync_ShouldReturnRepositoryResult(bool exists)
    {
        // Arrange
        const int id = 100;

        _repoMock
            .Setup(x => x.ExistsAsync(
                It.Is<Id>(i => i.Value == id),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(exists);

        // Act
        var result = await _sut.ExistsAsync(id);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(exists);

        _repoMock.Verify(
            x => x.ExistsAsync(
                It.Is<Id>(i => i.Value == id),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task ExistsAsync_ShouldReturnUnexpected_WhenRepositoryThrows()
    {
        // Arrange
        const int id = 100;

        _repoMock
            .Setup(x => x.ExistsAsync(
                It.IsAny<Id>(),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _sut.ExistsAsync(id);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(ServiceErrors.Common.Unexpected);
    }

    #endregion

    #region UpdateAsync

    [Fact]
    public async Task UpdateAsync_ShouldFail_WhenIdIsInvalid()
    {
        // Arrange
        var dto = CreateValidUpdateDto();

        // Act
        var result = await _sut.UpdateAsync(0, dto);

        // Assert
        result.IsFailure.Should().BeTrue();

        _repoMock.Verify(
            x => x.GetByIdAsync(
                It.IsAny<Id>(),
                It.IsAny<CancellationToken>()),
            Times.Never);

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnNotFound_WhenWorkoutPlanDoesNotExist()
    {
        // Arrange
        const int id = 100;
        var dto = CreateValidUpdateDto();

        _repoMock
            .Setup(x => x.GetByIdAsync(
                It.Is<Id>(i => i.Value == id),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((WorkoutPlan?)null);

        // Act
        var result = await _sut.UpdateAsync(id, dto);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(ServiceErrors.Common.NotFound);

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ShouldFail_WhenWorkoutPlanDataIsInvalid()
    {
        // Arrange
        const int id = 100;
        var workoutPlan = CreateValidWorkoutPlan();

        var dto = CreateValidUpdateDto() with
        {
            Name = "",
            EndDate = StartDate.AddDays(-1)
        };

        _repoMock
            .Setup(x => x.GetByIdAsync(
                It.Is<Id>(i => i.Value == id),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(workoutPlan);

        // Act
        var result = await _sut.UpdateAsync(id, dto);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().BeOfType<ValidationErrors>();

        workoutPlan.Name.Should().Be("Strength Program");
        workoutPlan.Description.Should().Be("Build strength and endurance.");
        workoutPlan.StartDate.Should().Be(StartDate);
        workoutPlan.EndDate.Should().Be(EndDate);

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateWorkoutPlan_WhenDataIsValid()
    {
        // Arrange
        const int id = 100;
        var workoutPlan = CreateValidWorkoutPlan();

        var dto = CreateValidUpdateDto() with
        {
            Name = "Advanced Strength Program",
            Description = "Updated workout description.",
            StartDate = StartDate.AddDays(5),
            EndDate = EndDate.AddDays(5),
            IsActive = false
        };

        _repoMock
            .Setup(x => x.GetByIdAsync(
                It.Is<Id>(i => i.Value == id),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(workoutPlan);

        _unitOfWorkMock
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _sut.UpdateAsync(id, dto);

        // Assert
        result.IsSuccess.Should().BeTrue();

        workoutPlan.Name.Should().Be(dto.Name);
        workoutPlan.Description.Should().Be(dto.Description);
        workoutPlan.StartDate.Should().Be(dto.StartDate);
        workoutPlan.EndDate.Should().Be(dto.EndDate);
        workoutPlan.IsActive.Should().Be(dto.IsActive);
        workoutPlan.UpdatedAt.Should().NotBeNull();

        _repoMock.Verify(
            x => x.GetByIdAsync(
                It.Is<Id>(i => i.Value == id),
                It.IsAny<CancellationToken>()),
            Times.Once);

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnUnexpected_WhenRepositoryThrows()
    {
        // Arrange
        const int id = 100;
        var dto = CreateValidUpdateDto();

        _repoMock
            .Setup(x => x.GetByIdAsync(
                It.IsAny<Id>(),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _sut.UpdateAsync(id, dto);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(ServiceErrors.Common.Unexpected);

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnUnexpected_WhenSaveChangesThrows()
    {
        // Arrange
        const int id = 100;
        var workoutPlan = CreateValidWorkoutPlan();
        var dto = CreateValidUpdateDto();

        _repoMock
            .Setup(x => x.GetByIdAsync(
                It.Is<Id>(i => i.Value == id),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(workoutPlan);

        _unitOfWorkMock
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _sut.UpdateAsync(id, dto);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(ServiceErrors.Common.Unexpected);

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    #endregion

    #region DeleteAsync

    [Fact]
    public async Task DeleteAsync_ShouldFail_WhenIdIsInvalid()
    {
        // Act
        var result = await _sut.DeleteAsync(0);

        // Assert
        result.IsFailure.Should().BeTrue();

        _repoMock.Verify(
            x => x.RemoveAsync(
                It.IsAny<Id>(),
                It.IsAny<CancellationToken>()),
            Times.Never);

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnNotFound_WhenWorkoutPlanDoesNotExist()
    {
        // Arrange
        const int id = 100;

        _repoMock
            .Setup(x => x.RemoveAsync(
                It.Is<Id>(i => i.Value == id),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _sut.DeleteAsync(id);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(ServiceErrors.Common.NotFound);

        _repoMock.Verify(
            x => x.RemoveAsync(
                It.Is<Id>(i => i.Value == id),
                It.IsAny<CancellationToken>()),
            Times.Once);

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_ShouldDeleteWorkoutPlan_WhenItExists()
    {
        // Arrange
        const int id = 100;

        _repoMock
            .Setup(x => x.RemoveAsync(
                It.Is<Id>(i => i.Value == id),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _unitOfWorkMock
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _sut.DeleteAsync(id);

        // Assert
        result.IsSuccess.Should().BeTrue();

        _repoMock.Verify(
            x => x.RemoveAsync(
                It.Is<Id>(i => i.Value == id),
                It.IsAny<CancellationToken>()),
            Times.Once);

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnUnexpected_WhenRepositoryThrows()
    {
        // Arrange
        const int id = 100;

        _repoMock
            .Setup(x => x.RemoveAsync(
                It.IsAny<Id>(),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _sut.DeleteAsync(id);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(ServiceErrors.Common.Unexpected);

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnUnexpected_WhenSaveChangesThrows()
    {
        // Arrange
        const int id = 100;

        _repoMock
            .Setup(x => x.RemoveAsync(
                It.Is<Id>(i => i.Value == id),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _unitOfWorkMock
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _sut.DeleteAsync(id);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(ServiceErrors.Common.Unexpected);

        _repoMock.Verify(
            x => x.RemoveAsync(
                It.Is<Id>(i => i.Value == id),
                It.IsAny<CancellationToken>()),
            Times.Once);

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    #endregion

    #region Helpers

    private static CreateWorkoutPlanDto CreateValidCreateDto()
    {
        return new CreateWorkoutPlanDto
        {
            MemberId = MemberId.Value,
            TrainerId = TrainerId.Value,
            Name = "Strength Program",
            Description = "Build strength and endurance.",
            StartDate = StartDate,
            EndDate = EndDate
        };
    }

    private static UpdateWorkoutPlanDto CreateValidUpdateDto()
    {
        return new UpdateWorkoutPlanDto
        {
            Name = "Strength Program",
            Description = "Build strength and endurance.",
            StartDate = StartDate,
            EndDate = EndDate,
            IsActive = true
        };
    }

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

    private void SetupGymExists()
    {
        _gymRepoMock
            .Setup(x => x.ExistsAsync(
                It.Is<Id>(id => id.Value == GymId.Value),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
    }

    private void SetupMemberNotFound()
    {
        _memberRepoMock
            .Setup(x => x.GetByIdAsync(
                It.Is<Id>(id => id.Value == MemberId.Value),
                It.IsAny<CancellationToken>(),
                It.IsAny<Expression<Func<Member, object>>[]>()))
            .ReturnsAsync((Member?)null);
    }

    private void SetupTrainerNotFound()
    {
        _trainerRepoMock
            .Setup(x => x.GetByIdAsync(
                It.Is<Id>(id => id.Value == TrainerId.Value),
                It.IsAny<CancellationToken>(),
                It.IsAny<Expression<Func<Trainer, object>>[]>()))
            .ReturnsAsync((Trainer?)null);
    }

    #endregion
}