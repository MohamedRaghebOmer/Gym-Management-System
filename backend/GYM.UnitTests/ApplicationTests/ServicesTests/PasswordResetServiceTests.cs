using FluentAssertions;
using GYM.Application.Abstractions.Caching;
using GYM.Application.Abstractions.Hashing;
using GYM.Application.DTOs.Authentication;
using GYM.Application.Errors;
using GYM.Application.Services;
using GYM.Application.ServicesInterfaces;
using GYM.Domain.Abstractions;
using GYM.Domain.Entities;
using GYM.Domain.Enums;
using GYM.Domain.Primitives;
using GYM.Domain.Repositories;
using GYM.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace GYM.UnitTests.ApplicationTests.ServicesTests;

public sealed class PasswordResetServiceTests
{
    [Fact]
    public async Task RequestPasswordResetAsync_UnknownEmailReturnsSuccessWithoutSending()
    {
        var context = CreateService();
        context.UserRepository
            .Setup(r => r.GetByEmailForVerificationAsync(
                It.IsAny<Email>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var result = await context.Service.RequestPasswordResetAsync(
            new ForgotPasswordRequestDto("unknown@example.com"));

        result.IsSuccess.Should().BeTrue();
        context.RedisService.Verify(
            r => r.StorePasswordResetTokenAsync(
                It.IsAny<int>(),
                It.IsAny<string>(),
                It.IsAny<TimeSpan>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
        context.EmailService.Verify(
            e => e.SendPasswordResetEmailAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task RequestPasswordResetAsync_VerifiedActiveUserStoresHashedTokenAndSendsEmail()
    {
        var context = CreateService();
        var user = CreateUser(emailVerified: true);
        context.UserRepository
            .Setup(r => r.GetByEmailForVerificationAsync(
                It.IsAny<Email>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        var result = await context.Service.RequestPasswordResetAsync(
            new ForgotPasswordRequestDto("user@example.com"));

        result.IsSuccess.Should().BeTrue();
        context.RedisService.Verify(
            r => r.StorePasswordResetTokenAsync(
                8,
                "reset-token-hash",
                TimeSpan.FromMinutes(15),
                It.IsAny<CancellationToken>()),
            Times.Once);
        context.EmailService.Verify(
            e => e.SendPasswordResetEmailAsync(
                "user@example.com",
                It.Is<string>(t => !string.IsNullOrWhiteSpace(t)),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task RequestPasswordResetAsync_UnverifiedUserReturnsSuccessWithoutSending()
    {
        var context = CreateService();
        var user = CreateUser(emailVerified: false);
        context.UserRepository
            .Setup(r => r.GetByEmailForVerificationAsync(
                It.IsAny<Email>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        var result = await context.Service.RequestPasswordResetAsync(
            new ForgotPasswordRequestDto("user@example.com"));

        result.IsSuccess.Should().BeTrue();
        context.EmailService.Verify(
            e => e.SendPasswordResetEmailAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task RequestPasswordResetAsync_CooldownActiveReturnsResendTooSoon()
    {
        var context = CreateService();
        context.RedisService
            .Setup(r => r.SetIfNotExistsAsync(
                It.IsAny<string>(),
                true,
                TimeSpan.FromSeconds(60),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await context.Service.RequestPasswordResetAsync(
            new ForgotPasswordRequestDto("user@example.com"));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be(ServiceErrors.PasswordReset.ResendTooSoon.Code);
        context.EmailService.Verify(
            e => e.SendPasswordResetEmailAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task ValidatePasswordResetTokenAsync_ValidTokenReturnsSuccessWithoutConsuming()
    {
        var context = CreateService();
        context.RedisService
            .Setup(r => r.GetPasswordResetTokenUserIdAsync(
                "reset-token-hash",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(8);

        var result = await context.Service.ValidatePasswordResetTokenAsync("raw-token");

        result.IsSuccess.Should().BeTrue();
        context.RedisService.Verify(
            r => r.ConsumePasswordResetTokenAsync(
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task ValidatePasswordResetTokenAsync_InvalidTokenReturnsError()
    {
        var context = CreateService();
        context.RedisService
            .Setup(r => r.GetPasswordResetTokenUserIdAsync(
                "reset-token-hash",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((int?)null);

        var result = await context.Service.ValidatePasswordResetTokenAsync("expired-token");

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be(ServiceErrors.PasswordReset.InvalidOrExpired.Code);
    }

    [Fact]
    public async Task ResetPasswordAsync_InvalidPasswordDoesNotConsumeToken()
    {
        var context = CreateService();

        var result = await context.Service.ResetPasswordAsync(
            new ResetPasswordRequestDto("raw-token", "short"));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be(ServiceErrors.Password.TooShort.Code);
        context.RedisService.Verify(
            r => r.ConsumePasswordResetTokenAsync(
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task ResetPasswordAsync_ValidTokenUpdatesPasswordRevokesRefreshTokensAndConsumesToken()
    {
        var context = CreateService();
        var user = CreateUser(emailVerified: true);
        var refreshToken = RefreshToken.Create(
            user.Id,
            "0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef",
            DateTimeOffset.UtcNow.AddDays(7),
            true).Value;

        context.RedisService
            .Setup(r => r.GetPasswordResetTokenUserIdAsync(
                "reset-token-hash",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(8);
        context.RedisService
            .Setup(r => r.ConsumePasswordResetTokenAsync(
                "reset-token-hash",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(8);
        context.UserRepository
            .Setup(r => r.GetByIdAsync(
                It.Is<Id>(id => id.Value == 8),
                It.IsAny<CancellationToken>(),
                It.IsAny<System.Linq.Expressions.Expression<Func<User, object>>[]>()))
            .ReturnsAsync(user);
        context.RefreshTokenRepository
            .Setup(r => r.GetAllNotRevokedTokensBelongToUserId(
                user.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([refreshToken]);

        var result = await context.Service.ResetPasswordAsync(
            new ResetPasswordRequestDto("raw-token", "BrandNewStrongPassword123!"));

        result.IsSuccess.Should().BeTrue();
        user.PasswordHash.Should().Be("new-password-hash");
        refreshToken.IsRevoked.Should().BeTrue();
        context.RedisService.Verify(
            r => r.ConsumePasswordResetTokenAsync(
                "reset-token-hash",
                It.IsAny<CancellationToken>()),
            Times.Once);
        context.UnitOfWork.Verify(
            u => u.CommitTransactionAsync(
                It.IsAny<IDbContextTransaction>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    private static (
        AuthService Service,
        Mock<IUserRepository> UserRepository,
        Mock<IRefreshTokenRepository> RefreshTokenRepository,
        Mock<IRedisService> RedisService,
        Mock<IEmailService> EmailService,
        Mock<IUnitOfWork> UnitOfWork) CreateService()
    {
        var gymRepository = new Mock<IGymRepository>();
        var emailService = new Mock<IEmailService>();
        var emailTokenHasher = new Mock<IEmailVerificationTokenHasher>();
        var personRepository = new Mock<IPersonRepository>();
        var userRepository = new Mock<IUserRepository>();
        var passwordHasher = new Mock<IPasswordHasher>();
        var refreshTokenHasher = new Mock<IRefreshTokenHasher>();
        var tokenService = new Mock<ITokenService>();
        var refreshTokenRepository = new Mock<IRefreshTokenRepository>();
        var redisService = new Mock<IRedisService>();
        var pendingRegistrationStore = new Mock<IPendingRegistrationStore>();
        var unitOfWork = new Mock<IUnitOfWork>();
        var transaction = new Mock<IDbContextTransaction>().Object;

        emailTokenHasher
            .Setup(h => h.Hash(It.IsAny<string>()))
            .Returns("reset-token-hash");
        passwordHasher
            .Setup(h => h.Hash(It.IsAny<string>()))
            .Returns("new-password-hash");
        redisService
            .Setup(r => r.SetIfNotExistsAsync(
                It.IsAny<string>(),
                true,
                TimeSpan.FromSeconds(60),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        redisService
            .Setup(r => r.TryIncrementIfBelowLimitAsync(
                It.IsAny<string>(),
                5,
                TimeSpan.FromHours(1),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        unitOfWork
            .Setup(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(transaction);
        unitOfWork
            .Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        unitOfWork
            .Setup(u => u.CommitTransactionAsync(transaction, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        unitOfWork
            .Setup(u => u.RollbackTransactionAsync(transaction, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var service = new AuthService(
            gymRepository.Object,
            emailService.Object,
            emailTokenHasher.Object,
            redisService.Object,
            pendingRegistrationStore.Object,
            personRepository.Object,
            userRepository.Object,
            passwordHasher.Object,
            refreshTokenHasher.Object,
            tokenService.Object,
            refreshTokenRepository.Object,
            NullLogger<AuthService>.Instance,
            unitOfWork.Object,
            Mock.Of<IGoogleOAuthClient>());

        return (
            service,
            userRepository,
            refreshTokenRepository,
            redisService,
            emailService,
            unitOfWork);
    }

    private static User CreateUser(bool emailVerified)
    {
        var person = Person.Create(
            Id.FromDatabase(7),
            "Test User",
            Phone.Create("+1234567890").Value,
            Email.Create("user@example.com").Value,
            DateOfBirth.Create(new DateOnly(1990, 1, 1)).Value,
            Gender.Male,
            null).Value;
        SetEntityId(person, 7);
        if (emailVerified)
            person.VerifyEmail(DateTimeOffset.UtcNow);

        var user = User.Create(
            person.Id,
            Username.Create("testuser").Value,
            "old-password-hash",
            Role.Constants.AdminRoleId).Value;
        SetEntityId(user, 8);
        typeof(User).GetProperty(nameof(User.Person))!.SetValue(user, person);
        return user;
    }

    private static void SetEntityId(Entity entity, int id) =>
        typeof(Entity).GetProperty(nameof(Entity.Id))!
            .SetValue(entity, Id.FromDatabase(id));
}
