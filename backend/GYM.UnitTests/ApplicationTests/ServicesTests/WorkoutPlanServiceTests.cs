using System.Linq.Expressions;
using System.Reflection;
using FluentAssertions;
using GYM.Application.DTOs.WorkoutPlan;
using GYM.Application.Errors;
using GYM.Application.Services;
using GYM.Domain.Abstractions;
using GYM.Domain.Entities;
using GYM.Domain.Enums;
using GYM.Domain.Errors;
using GYM.Domain.Primitives;
using GYM.Domain.Repositories;
using GYM.Domain.Shared;
using GYM.Domain.ValueObjects;
using Microsoft.Extensions.Logging;
using Moq;

namespace GYM.UnitTests.ApplicationTests.ServicesTests;

public sealed class WorkoutPlanServiceTests
{
    private static readonly Id GymId = Id.FromDatabase(30);
    private static readonly Id OtherGymId = Id.FromDatabase(99);
    private static readonly Id MemberId = Id.FromDatabase(10);
    private static readonly Id TrainerId = Id.FromDatabase(20);

    private static readonly DateOnly StartDate = new(2026, 11, 7);
    private static readonly DateOnly EndDate = new(2026, 12, 7);

    // A fixed past date, so the "join/hire date cannot be in the future" rules never fail.
    private static readonly DateOnly PastDate = new(2025, 1, 1);

    // Any defined enum member works; the service never reads the gender.
    private static readonly Gender ValidGender = Enum.GetValues<Gender>().First();

    private readonly Mock<IGymRepository> _gymRepoMock = new();
    private readonly Mock<ILogger<WorkoutPlanService>> _loggerMock = new();
    private readonly Mock<IMemberRepository> _memberRepoMock = new();
    private readonly Mock<IWorkoutPlanRepository> _repoMock = new();

    private readonly WorkoutPlanService _sut;
    private readonly Mock<ITrainerRepository> _trainerRepoMock = new();
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();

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
    public async Task CreateAsync_ShouldFail_WhenAllIdsAreInvalid()
    {
        // Arrange
        var dto = CreateValidCreateDto() with { MemberId = 0, TrainerId = -1 };

        // Act
        var result = await _sut.CreateAsync(0, dto);

        // Assert
        result.IsFailure.Should().BeTrue();
        var validationErrors = result.Error.Should().BeOfType<ValidationErrors>().Subject;
        validationErrors.Errors.Should().HaveCount(3);
        validationErrors.Errors.Should()
            .AllSatisfy(e => e.Should().Be(DomainErrors.ValueObjects.Id.LessThanOrEqualToZero));

        VerifyNoLookups();
        VerifyNothingPersisted();
    }

    [Fact]
    public async Task CreateAsync_ShouldSkipGymCheck_WhenOnlyGymIdIsInvalid()
    {
        // Arrange
        // Member and trainer are "not found" so the service never has to compare their gym
        // with the (invalid) gym id.
        SetupMember(null);
        SetupTrainer(null);

        // Act
        var result = await _sut.CreateAsync(0, CreateValidCreateDto());

        // Assert
        result.IsFailure.Should().BeTrue();
        var validationErrors = result.Error.Should().BeOfType<ValidationErrors>().Subject;
        validationErrors.Errors.Should().BeEquivalentTo(new[]
        {
            DomainErrors.ValueObjects.Id.LessThanOrEqualToZero,
            ServiceErrors.Member.NotFound,
            ServiceErrors.Trainer.NotFound
        });

        _gymRepoMock.Verify(
            x => x.ExistsAsync(It.IsAny<Id>(), It.IsAny<CancellationToken>()),
            Times.Never);
        VerifyNothingPersisted();
    }

    [Fact]
    public async Task CreateAsync_ShouldReturnSingleIdError_WhenOnlyMemberIdIsInvalid()
    {
        // Arrange
        var dto = CreateValidCreateDto() with { MemberId = 0 };

        SetupGymExists();
        SetupTrainer(CreateTrainerInGym(GymId));

        // Act
        var result = await _sut.CreateAsync(GymId.Value, dto);

        // Assert
        result.IsFailure.Should().BeTrue();
        var validationErrors = result.Error.Should().BeOfType<ValidationErrors>().Subject;
        validationErrors.Errors.Should().ContainSingle()
            .Which.Should().Be(DomainErrors.ValueObjects.Id.LessThanOrEqualToZero);

        _memberRepoMock.Verify(
            x => x.GetByIdAsync(
                It.IsAny<Id>(),
                It.IsAny<CancellationToken>(),
                It.IsAny<Expression<Func<Member, object>>[]>()),
            Times.Never);
        VerifyNothingPersisted();
    }

    [Fact]
    public async Task CreateAsync_ShouldReturnSingleIdError_WhenOnlyTrainerIdIsInvalid()
    {
        // Arrange
        var dto = CreateValidCreateDto() with { TrainerId = 0 };

        SetupGymExists();
        SetupMember(CreateMemberInGym(GymId));

        // Act
        var result = await _sut.CreateAsync(GymId.Value, dto);

        // Assert
        result.IsFailure.Should().BeTrue();
        var validationErrors = result.Error.Should().BeOfType<ValidationErrors>().Subject;
        validationErrors.Errors.Should().ContainSingle()
            .Which.Should().Be(DomainErrors.ValueObjects.Id.LessThanOrEqualToZero);

        _trainerRepoMock.Verify(
            x => x.GetByIdAsync(
                It.IsAny<Id>(),
                It.IsAny<CancellationToken>(),
                It.IsAny<Expression<Func<Trainer, object>>[]>()),
            Times.Never);
        VerifyNothingPersisted();
    }

    [Fact]
    public async Task CreateAsync_ShouldReturnGymNotFound_WhenGymDoesNotExist()
    {
        // Arrange
        _gymRepoMock
            .Setup(x => x.ExistsAsync(
                It.Is<Id>(id => id.Value == GymId.Value),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        SetupMember(CreateMemberInGym(GymId));
        SetupTrainer(CreateTrainerInGym(GymId));

        // Act
        var result = await _sut.CreateAsync(GymId.Value, CreateValidCreateDto());

        // Assert
        result.IsFailure.Should().BeTrue();
        var validationErrors = result.Error.Should().BeOfType<ValidationErrors>().Subject;
        validationErrors.Errors.Should().ContainSingle()
            .Which.Should().Be(ServiceErrors.Gym.NotFound);

        VerifyNothingPersisted();
    }

    [Fact]
    public async Task CreateAsync_ShouldReturnAllNotFoundErrors_WhenGymMemberAndTrainerDoNotExist()
    {
        // Arrange
        _gymRepoMock
            .Setup(x => x.ExistsAsync(It.IsAny<Id>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        SetupMember(null);
        SetupTrainer(null);

        // Act
        var result = await _sut.CreateAsync(GymId.Value, CreateValidCreateDto());

        // Assert
        result.IsFailure.Should().BeTrue();
        var validationErrors = result.Error.Should().BeOfType<ValidationErrors>().Subject;
        validationErrors.Errors.Should().BeEquivalentTo(new[]
        {
            ServiceErrors.Gym.NotFound,
            ServiceErrors.Member.NotFound,
            ServiceErrors.Trainer.NotFound
        });

        VerifyNothingPersisted();
    }

    [Fact]
    public async Task CreateAsync_ShouldReturnMemberAndTrainerNotFound_WhenGymExists()
    {
        // Arrange
        SetupGymExists();
        SetupMember(null);
        SetupTrainer(null);

        // Act
        var result = await _sut.CreateAsync(GymId.Value, CreateValidCreateDto());

        // Assert
        result.IsFailure.Should().BeTrue();
        var validationErrors = result.Error.Should().BeOfType<ValidationErrors>().Subject;
        validationErrors.Errors.Should().BeEquivalentTo(new[]
        {
            ServiceErrors.Member.NotFound,
            ServiceErrors.Trainer.NotFound
        });

        VerifyNothingPersisted();
    }

    [Fact]
    public async Task CreateAsync_ShouldReturnMemberGymMismatch_WhenMemberBelongsToAnotherGym()
    {
        // Arrange
        SetupGymExists();
        SetupMember(CreateMemberInGym(OtherGymId));
        SetupTrainer(CreateTrainerInGym(GymId));

        // Act
        var result = await _sut.CreateAsync(GymId.Value, CreateValidCreateDto());

        // Assert
        result.IsFailure.Should().BeTrue();
        var validationErrors = result.Error.Should().BeOfType<ValidationErrors>().Subject;
        validationErrors.Errors.Should().ContainSingle()
            .Which.Should().Be(ServiceErrors.WorkoutPlan.MemberGymMismatch);

        VerifyNothingPersisted();
    }

    [Fact]
    public async Task CreateAsync_ShouldReturnTrainerGymMismatch_WhenTrainerBelongsToAnotherGym()
    {
        // Arrange
        SetupGymExists();
        SetupMember(CreateMemberInGym(GymId));
        SetupTrainer(CreateTrainerInGym(OtherGymId));

        // Act
        var result = await _sut.CreateAsync(GymId.Value, CreateValidCreateDto());

        // Assert
        result.IsFailure.Should().BeTrue();
        var validationErrors = result.Error.Should().BeOfType<ValidationErrors>().Subject;
        validationErrors.Errors.Should().ContainSingle()
            .Which.Should().Be(ServiceErrors.WorkoutPlan.TrainerGymMismatch);

        VerifyNothingPersisted();
    }

    [Fact]
    public async Task CreateAsync_ShouldReturnBothMismatchErrors_WhenMemberAndTrainerBelongToAnotherGym()
    {
        // Arrange
        SetupGymExists();
        SetupMember(CreateMemberInGym(OtherGymId));
        SetupTrainer(CreateTrainerInGym(OtherGymId));

        // Act
        var result = await _sut.CreateAsync(GymId.Value, CreateValidCreateDto());

        // Assert
        result.IsFailure.Should().BeTrue();
        var validationErrors = result.Error.Should().BeOfType<ValidationErrors>().Subject;
        validationErrors.Errors.Should().BeEquivalentTo(new[]
        {
            ServiceErrors.WorkoutPlan.MemberGymMismatch,
            ServiceErrors.WorkoutPlan.TrainerGymMismatch
        });

        VerifyNothingPersisted();
    }

    [Fact]
    public async Task CreateAsync_ShouldReturnDomainValidationErrors_WhenWorkoutPlanDataIsInvalid()
    {
        // Arrange
        // A whitespace-only name is trimmed to empty, and EndDate == StartDate is not allowed.
        var dto = CreateValidCreateDto() with
        {
            Name = "   ",
            EndDate = StartDate
        };

        SetupValidCreateScenario();

        // Act
        var result = await _sut.CreateAsync(GymId.Value, dto);

        // Assert
        result.IsFailure.Should().BeTrue();
        var validationErrors = result.Error.Should().BeOfType<ValidationErrors>().Subject;
        validationErrors.Errors.Should().BeEquivalentTo(new[]
        {
            DomainErrors.Entities.WorkoutPlan.Name.Required,
            DomainErrors.Entities.WorkoutPlan.EndDate.BeforeStartDate
        });

        VerifyNothingPersisted();
    }

    [Fact]
    public async Task CreateAsync_ShouldAddWorkoutPlanSaveChangesAndReturnId_WhenRequestIsValid()
    {
        // Arrange
        const int generatedId = 555;
        var cancellationToken = new CancellationTokenSource().Token;
        var dto = CreateValidCreateDto() with
        {
            Name = "  Strength Program  ",
            Description = "  Build strength and endurance.  "
        };

        SetupValidCreateScenario();

        WorkoutPlan? added = null;
        _repoMock
            .Setup(x => x.Add(It.IsAny<WorkoutPlan>()))
            .Callback<WorkoutPlan>(wp => added = wp);

        // Simulate the database generating the Id when the changes are saved.
        _unitOfWorkMock
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Callback(() => SetEntityId(added!, generatedId))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _sut.CreateAsync(GymId.Value, dto, cancellationToken);

        // Assert
        AssertSuccess(result);
        result.Value.Should().Be(generatedId);

        added.Should().NotBeNull();
        added!.GymId.Should().Be(GymId);
        added.MemberId.Should().Be(MemberId);
        added.TrainerId.Should().Be(TrainerId);
        added.Name.Should().Be("Strength Program");
        added.Description.Should().Be("Build strength and endurance.");
        added.StartDate.Should().Be(StartDate);
        added.EndDate.Should().Be(EndDate);
        added.IsActive.Should().BeTrue();

        _repoMock.Verify(x => x.Add(It.IsAny<WorkoutPlan>()), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(cancellationToken), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ShouldReturnUnexpected_WhenGymRepositoryThrows()
    {
        // Arrange
        _gymRepoMock
            .Setup(x => x.ExistsAsync(It.IsAny<Id>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _sut.CreateAsync(GymId.Value, CreateValidCreateDto());

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(ServiceErrors.Common.Unexpected);

        VerifyNothingPersisted();
    }

    [Fact]
    public async Task CreateAsync_ShouldReturnUnexpected_WhenMemberRepositoryThrows()
    {
        // Arrange
        SetupGymExists();

        _memberRepoMock
            .Setup(x => x.GetByIdAsync(
                It.IsAny<Id>(),
                It.IsAny<CancellationToken>(),
                It.IsAny<Expression<Func<Member, object>>[]>()))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _sut.CreateAsync(GymId.Value, CreateValidCreateDto());

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(ServiceErrors.Common.Unexpected);

        VerifyNothingPersisted();
    }

    [Fact]
    public async Task CreateAsync_ShouldReturnUnexpected_WhenTrainerRepositoryThrows()
    {
        // Arrange
        SetupGymExists();
        SetupMember(CreateMemberInGym(GymId));

        _trainerRepoMock
            .Setup(x => x.GetByIdAsync(
                It.IsAny<Id>(),
                It.IsAny<CancellationToken>(),
                It.IsAny<Expression<Func<Trainer, object>>[]>()))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _sut.CreateAsync(GymId.Value, CreateValidCreateDto());

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(ServiceErrors.Common.Unexpected);

        VerifyNothingPersisted();
    }

    [Fact]
    public async Task CreateAsync_ShouldReturnUnexpected_WhenSaveChangesThrows()
    {
        // Arrange
        SetupValidCreateScenario();

        _unitOfWorkMock
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _sut.CreateAsync(GymId.Value, CreateValidCreateDto());

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(ServiceErrors.Common.Unexpected);

        _repoMock.Verify(x => x.Add(It.IsAny<WorkoutPlan>()), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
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
        result.Error.Should().Be(DomainErrors.ValueObjects.Id.LessThanOrEqualToZero);

        _repoMock.Verify(
            x => x.GetByIdAsync(It.IsAny<Id>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNotFound_WhenWorkoutPlanDoesNotExist()
    {
        // Arrange
        const int id = 100;

        _repoMock
            .Setup(x => x.GetByIdAsync(It.Is<Id>(i => i.Value == id), It.IsAny<CancellationToken>()))
            .ReturnsAsync((WorkoutPlan?)null);

        // Act
        var result = await _sut.GetByIdAsync(id);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(ServiceErrors.Common.NotFound);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnMappedDto_WhenWorkoutPlanExists()
    {
        // Arrange
        const int id = 100;
        var workoutPlan = CreateValidWorkoutPlan(id);

        SetupWorkoutPlan(id, workoutPlan);

        // Act
        var result = await _sut.GetByIdAsync(id);

        // Assert
        AssertSuccess(result);

        var dto = result.Value;
        dto.Id.Should().Be(id);
        dto.MemberId.Should().Be(MemberId.Value);
        dto.TrainerId.Should().Be(TrainerId.Value);
        dto.Name.Should().Be("Strength Program");
        dto.Description.Should().Be("Build strength and endurance.");
        dto.StartDate.Should().Be(StartDate);
        dto.EndDate.Should().Be(EndDate);
        dto.IsActive.Should().BeTrue();
        dto.CreatedAt.Should().Be(workoutPlan.CreatedAt);
        dto.UpdatedAt.Should().BeNull();

        _repoMock.Verify(
            x => x.GetByIdAsync(It.Is<Id>(i => i.Value == id), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnUnexpected_WhenRepositoryThrows()
    {
        // Arrange
        _repoMock
            .Setup(x => x.GetByIdAsync(It.IsAny<Id>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _sut.GetByIdAsync(100);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(ServiceErrors.Common.Unexpected);
    }

    #endregion

    #region GetAllAsync

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllWorkoutPlansMappedToDtos()
    {
        // Arrange
        var workoutPlans = new List<WorkoutPlan>
        {
            CreateValidWorkoutPlan(1),
            CreateValidWorkoutPlan(2)
        };

        _repoMock
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(workoutPlans);

        // Act
        var result = await _sut.GetAllAsync();

        // Assert
        AssertSuccess(result);
        result.Value.Should().HaveCount(2);
        result.Value.Select(d => d.Id).Should().Equal(1, 2);

        _repoMock.Verify(x => x.GetAllAsync(It.IsAny<CancellationToken>()), Times.Once);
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
        AssertSuccess(result);
        result.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task GetAllAsync_ShouldPassCancellationTokenToRepository()
    {
        // Arrange
        var cancellationToken = new CancellationTokenSource().Token;

        _repoMock
            .Setup(x => x.GetAllAsync(cancellationToken))
            .ReturnsAsync(new List<WorkoutPlan>());

        // Act
        var result = await _sut.GetAllAsync(cancellationToken);

        // Assert
        AssertSuccess(result);
        _repoMock.Verify(x => x.GetAllAsync(cancellationToken), Times.Once);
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
        result.Error.Should().Be(DomainErrors.ValueObjects.Id.LessThanOrEqualToZero);

        _repoMock.Verify(
            x => x.ExistsAsync(It.IsAny<Id>(), It.IsAny<CancellationToken>()),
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
            .Setup(x => x.ExistsAsync(It.Is<Id>(i => i.Value == id), It.IsAny<CancellationToken>()))
            .ReturnsAsync(exists);

        // Act
        var result = await _sut.ExistsAsync(id);

        // Assert
        AssertSuccess(result);
        result.Value.Should().Be(exists);

        _repoMock.Verify(
            x => x.ExistsAsync(It.Is<Id>(i => i.Value == id), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task ExistsAsync_ShouldReturnUnexpected_WhenRepositoryThrows()
    {
        // Arrange
        _repoMock
            .Setup(x => x.ExistsAsync(It.IsAny<Id>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _sut.ExistsAsync(100);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(ServiceErrors.Common.Unexpected);
    }

    #endregion

    #region UpdateAsync

    [Fact]
    public async Task UpdateAsync_ShouldFail_WhenIdIsInvalid()
    {
        // Act
        var result = await _sut.UpdateAsync(0, CreateValidUpdateDto());

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(DomainErrors.ValueObjects.Id.LessThanOrEqualToZero);

        _repoMock.Verify(
            x => x.GetByIdAsync(It.IsAny<Id>(), It.IsAny<CancellationToken>()),
            Times.Never);
        VerifyNothingPersisted();
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnNotFound_WhenWorkoutPlanDoesNotExist()
    {
        // Arrange
        const int id = 100;

        _repoMock
            .Setup(x => x.GetByIdAsync(It.Is<Id>(i => i.Value == id), It.IsAny<CancellationToken>()))
            .ReturnsAsync((WorkoutPlan?)null);

        // Act
        var result = await _sut.UpdateAsync(id, CreateValidUpdateDto());

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(ServiceErrors.Common.NotFound);

        VerifyNothingPersisted();
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnValidationErrors_AndKeepOriginalValues_WhenDataIsInvalid()
    {
        // Arrange
        const int id = 100;
        var workoutPlan = CreateValidWorkoutPlan(id);

        var dto = CreateValidUpdateDto() with
        {
            Name = "",
            EndDate = StartDate.AddDays(-1)
        };

        SetupWorkoutPlan(id, workoutPlan);

        // Act
        var result = await _sut.UpdateAsync(id, dto);

        // Assert
        result.IsFailure.Should().BeTrue();
        var validationErrors = result.Error.Should().BeOfType<ValidationErrors>().Subject;
        validationErrors.Errors.Should().BeEquivalentTo(new[]
        {
            DomainErrors.Entities.WorkoutPlan.Name.Required,
            DomainErrors.Entities.WorkoutPlan.EndDate.BeforeStartDate
        });

        // The entity must stay untouched when validation fails.
        workoutPlan.Name.Should().Be("Strength Program");
        workoutPlan.Description.Should().Be("Build strength and endurance.");
        workoutPlan.StartDate.Should().Be(StartDate);
        workoutPlan.EndDate.Should().Be(EndDate);
        workoutPlan.UpdatedAt.Should().BeNull();

        VerifyNothingPersisted();
    }

    [Fact]
    public async Task UpdateAsync_ShouldFail_WhenEndDateEqualsStartDate()
    {
        // Arrange
        const int id = 100;
        var workoutPlan = CreateValidWorkoutPlan(id);
        var dto = CreateValidUpdateDto() with { EndDate = StartDate };

        SetupWorkoutPlan(id, workoutPlan);

        // Act
        var result = await _sut.UpdateAsync(id, dto);

        // Assert
        result.IsFailure.Should().BeTrue();
        var validationErrors = result.Error.Should().BeOfType<ValidationErrors>().Subject;
        validationErrors.Errors.Should().ContainSingle()
            .Which.Should().Be(DomainErrors.Entities.WorkoutPlan.EndDate.BeforeStartDate);

        VerifyNothingPersisted();
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateWorkoutPlanAndSaveChanges_WhenDataIsValid()
    {
        // Arrange
        const int id = 100;
        var cancellationToken = new CancellationTokenSource().Token;
        var workoutPlan = CreateValidWorkoutPlan(id);

        var dto = CreateValidUpdateDto() with
        {
            Name = "  Advanced Strength Program  ",
            Description = "  Updated workout description.  ",
            StartDate = StartDate.AddDays(5),
            EndDate = EndDate.AddDays(5),
            IsActive = false
        };

        SetupWorkoutPlan(id, workoutPlan);

        _unitOfWorkMock
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _sut.UpdateAsync(id, dto, cancellationToken);

        // Assert
        AssertSuccess(result);

        workoutPlan.Name.Should().Be("Advanced Strength Program");
        workoutPlan.Description.Should().Be("Updated workout description.");
        workoutPlan.StartDate.Should().Be(dto.StartDate);
        workoutPlan.EndDate.Should().Be(dto.EndDate);
        workoutPlan.IsActive.Should().BeFalse();
        workoutPlan.UpdatedAt.Should().NotBeNull();

        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(cancellationToken), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ShouldClearOptionalFields_WhenDescriptionAndEndDateAreNull()
    {
        // Arrange
        const int id = 100;
        var workoutPlan = CreateValidWorkoutPlan(id);
        var dto = CreateValidUpdateDto() with { Description = null, EndDate = null };

        SetupWorkoutPlan(id, workoutPlan);

        _unitOfWorkMock
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _sut.UpdateAsync(id, dto);

        // Assert
        AssertSuccess(result);
        workoutPlan.Description.Should().BeNull();
        workoutPlan.EndDate.Should().BeNull();

        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnUnexpected_WhenRepositoryThrows()
    {
        // Arrange
        _repoMock
            .Setup(x => x.GetByIdAsync(It.IsAny<Id>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _sut.UpdateAsync(100, CreateValidUpdateDto());

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(ServiceErrors.Common.Unexpected);

        VerifyNothingPersisted();
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnUnexpected_WhenSaveChangesThrows()
    {
        // Arrange
        const int id = 100;

        SetupWorkoutPlan(id, CreateValidWorkoutPlan(id));

        _unitOfWorkMock
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _sut.UpdateAsync(id, CreateValidUpdateDto());

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(ServiceErrors.Common.Unexpected);

        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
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
        result.Error.Should().Be(DomainErrors.ValueObjects.Id.LessThanOrEqualToZero);

        _repoMock.Verify(
            x => x.RemoveAsync(It.IsAny<Id>(), It.IsAny<CancellationToken>()),
            Times.Never);
        VerifyNothingPersisted();
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnNotFound_WhenWorkoutPlanDoesNotExist()
    {
        // Arrange
        const int id = 100;

        _repoMock
            .Setup(x => x.RemoveAsync(It.Is<Id>(i => i.Value == id), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _sut.DeleteAsync(id);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(ServiceErrors.Common.NotFound);

        _repoMock.Verify(
            x => x.RemoveAsync(It.Is<Id>(i => i.Value == id), It.IsAny<CancellationToken>()),
            Times.Once);
        VerifyNothingPersisted();
    }

    [Fact]
    public async Task DeleteAsync_ShouldDeleteWorkoutPlanAndSaveChanges_WhenItExists()
    {
        // Arrange
        const int id = 100;
        var cancellationToken = new CancellationTokenSource().Token;

        _repoMock
            .Setup(x => x.RemoveAsync(It.Is<Id>(i => i.Value == id), cancellationToken))
            .ReturnsAsync(true);

        _unitOfWorkMock
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _sut.DeleteAsync(id, cancellationToken);

        // Assert
        AssertSuccess(result);

        _repoMock.Verify(
            x => x.RemoveAsync(It.Is<Id>(i => i.Value == id), cancellationToken),
            Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(cancellationToken), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnUnexpected_WhenRepositoryThrows()
    {
        // Arrange
        _repoMock
            .Setup(x => x.RemoveAsync(It.IsAny<Id>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _sut.DeleteAsync(100);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(ServiceErrors.Common.Unexpected);

        VerifyNothingPersisted();
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnUnexpected_WhenSaveChangesThrows()
    {
        // Arrange
        const int id = 100;

        _repoMock
            .Setup(x => x.RemoveAsync(It.Is<Id>(i => i.Value == id), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _unitOfWorkMock
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _sut.DeleteAsync(id);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(ServiceErrors.Common.Unexpected);

        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    #endregion

    #region Helpers

    /// <summary>
    ///     The service swallows every exception and returns Unexpected. When a test fails, this helper
    ///     surfaces the real exception that was logged so the root cause is visible immediately.
    /// </summary>
    private void AssertSuccess(Result result)
    {
        var details = result.IsSuccess
            ? string.Empty
            : $"Error: {result.Error.Code}. Logged exception: {GetLoggedException()?.ToString() ?? "none"}";

        result.IsSuccess.Should().BeTrue("{0}", details);
    }

    private Exception? GetLoggedException()
    {
        // ILogger.Log<TState>(logLevel, eventId, state, exception, formatter): the exception is argument #3.
        return _loggerMock.Invocations
            .Where(i => i.Method.Name == nameof(ILogger.Log))
            .Select(i => i.Arguments.ElementAtOrDefault(3))
            .OfType<Exception>()
            .FirstOrDefault();
    }

    private void VerifyNothingPersisted()
    {
        _repoMock.Verify(x => x.Add(It.IsAny<WorkoutPlan>()), Times.Never);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    private void VerifyNoLookups()
    {
        _gymRepoMock.Verify(
            x => x.ExistsAsync(It.IsAny<Id>(), It.IsAny<CancellationToken>()),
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
    }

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

    /// <summary>
    ///     Creates a valid WorkoutPlan. In production the database generates the Id, so tests that map
    ///     the entity to a DTO must assign it explicitly (WorkoutResponseDto reads Id.Value).
    /// </summary>
    private static WorkoutPlan CreateValidWorkoutPlan(int? persistedId = null)
    {
        var result = WorkoutPlan.Create(
            GymId,
            MemberId,
            TrainerId,
            "Strength Program",
            "Build strength and endurance.",
            StartDate,
            EndDate);

        result.IsSuccess.Should().BeTrue(
            "workout plan setup failed: {0}",
            result.IsFailure ? result.Error.Code : string.Empty);

        var workoutPlan = result.Value;

        if (persistedId.HasValue)
            SetEntityId(workoutPlan, persistedId.Value);

        return workoutPlan;
    }

    /// <summary>
    ///     Builds a real Member whose Person belongs to the given gym.
    /// </summary>
    private static Member CreateMemberInGym(Id gymId)
    {
        var person = CreatePersonInGym(gymId);

        var result = Member.Create(
            Id.FromDatabase(1),
            null,
            null,
            null,
            PastDate,
            null);

        result.IsSuccess.Should().BeTrue(
            "member setup failed: {0}",
            result.IsFailure ? result.Error.Code : string.Empty);

        // Person has a private setter (normally populated by EF Core through the navigation).
        SetPrivateProperty(result.Value, nameof(Member.Person), person);

        return result.Value;
    }

    /// <summary>
    ///     Builds a real Trainer whose Person belongs to the given gym.
    /// </summary>
    private static Trainer CreateTrainerInGym(Id gymId)
    {
        var person = CreatePersonInGym(gymId);

        var result = Trainer.Create(
            Id.FromDatabase(1),
            null,
            PastDate,
            null);

        result.IsSuccess.Should().BeTrue(
            "trainer setup failed: {0}",
            result.IsFailure ? result.Error.Code : string.Empty);

        SetPrivateProperty(result.Value, nameof(Trainer.Person), person);

        return result.Value;
    }

    private static Person CreatePersonInGym(Id gymId)
    {
        // Phone is passed as null because neither Person.Create nor the service under test reads it.
        var result = Person.Create(
            gymId,
            "John Doe",
            null!,
            null,
            DateOfBirth.Create(new DateOnly(1990, 1, 1)).Value,
            ValidGender,
            null);

        result.IsSuccess.Should().BeTrue(
            "person setup failed: {0}",
            result.IsFailure ? result.Error.Code : string.Empty);

        return result.Value;
    }

    /// <summary>
    ///     Simulates the database generating the Id. Entity.Id has a protected setter, so the property
    ///     is resolved on Entity itself to make sure the setter is reachable.
    /// </summary>
    private static void SetEntityId(Entity entity, int value)
    {
        SetPrivateProperty<Entity>(entity, nameof(Entity.Id), Id.FromDatabase(value));
    }

    private static void SetPrivateProperty<TDeclaring>(TDeclaring target, string propertyName, object? value)
        where TDeclaring : class
    {
        var property = typeof(TDeclaring).GetProperty(
                           propertyName,
                           BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                       ?? throw new InvalidOperationException(
                           $"Property '{propertyName}' was not found on '{typeof(TDeclaring).Name}'.");

        property.SetValue(target, value);
    }

    private void SetupValidCreateScenario()
    {
        SetupGymExists();
        SetupMember(CreateMemberInGym(GymId));
        SetupTrainer(CreateTrainerInGym(GymId));
    }

    private void SetupGymExists()
    {
        _gymRepoMock
            .Setup(x => x.ExistsAsync(
                It.Is<Id>(id => id.Value == GymId.Value),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
    }

    private void SetupMember(Member? member)
    {
        _memberRepoMock
            .Setup(x => x.GetByIdAsync(
                It.Is<Id>(id => id.Value == MemberId.Value),
                It.IsAny<CancellationToken>(),
                It.IsAny<Expression<Func<Member, object>>[]>()))
            .ReturnsAsync(member);
    }

    private void SetupTrainer(Trainer? trainer)
    {
        _trainerRepoMock
            .Setup(x => x.GetByIdAsync(
                It.Is<Id>(id => id.Value == TrainerId.Value),
                It.IsAny<CancellationToken>(),
                It.IsAny<Expression<Func<Trainer, object>>[]>()))
            .ReturnsAsync(trainer);
    }

    private void SetupWorkoutPlan(int id, WorkoutPlan workoutPlan)
    {
        _repoMock
            .Setup(x => x.GetByIdAsync(It.Is<Id>(i => i.Value == id), It.IsAny<CancellationToken>()))
            .ReturnsAsync(workoutPlan);
    }

    #endregion
}