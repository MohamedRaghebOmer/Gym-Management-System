using System.Security.Cryptography;
using System.Text;
using FluentAssertions;
using GYM.Application.Abstractions.Caching;
using GYM.Application.Abstractions.Hashing;
using GYM.Application.DTOs.Authentication;
using GYM.Application.DTOs.Tokens;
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

public sealed class AuthServiceTests
{
    [Fact]
    public async Task InitiateRegistrationAsync_StoresOnlyEmailAndSendsVerification()
    {
        var context = CreateService();
        PendingRegistrationData? storedRegistration = null;
        context.PersonRepository
            .Setup(repository => repository.GetEmailVerificationStatusAsync(
                It.IsAny<Email>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((bool?)null);
        context.PendingRegistrationStore
            .Setup(store => store.TryCreateAsync(
                It.IsAny<PendingRegistrationData>(),
                It.IsAny<string>(),
                TimeSpan.FromMinutes(30),
                It.IsAny<CancellationToken>()))
            .Callback<PendingRegistrationData, string, TimeSpan, CancellationToken>(
                (registration, _, _, _) => storedRegistration = registration)
            .ReturnsAsync(PendingRegistrationCreationResult.Created);
        context.EmailService
            .Setup(email => email.SendVerificationEmailAsync(
                "test@example.com",
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var result = await context.Service.InitiateRegistrationAsync(
            new InitiateRegistrationRequestDto(" test@example.com "));

        result.IsSuccess.Should().BeTrue();
        result.Value.RequiresPassword.Should().BeFalse();
        storedRegistration.Should().NotBeNull();
        storedRegistration!.Email.Should().Be("test@example.com");
        storedRegistration.EmailHash.Should().Be(HashEmail("test@example.com"));
        storedRegistration.RegistrationTokenHash.Should().BeNull();
        context.EmailService.Verify(
            email => email.SendVerificationEmailAsync(
                "test@example.com",
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
        context.GymRepository.Verify(
            repository => repository.Add(It.IsAny<Gym>()),
            Times.Never);
        context.PersonRepository.Verify(
            repository => repository.Add(It.IsAny<Person>()),
            Times.Never);
        context.UserRepository.Verify(
            repository => repository.Add(It.IsAny<User>()),
            Times.Never);
        context.UnitOfWork.Verify(
            work => work.BeginTransactionAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task InitiateRegistrationAsync_CooldownActiveDoesNotSendVerificationEmail()
    {
        var context = CreateService();
        context.PendingRegistrationStore
            .Setup(store => store.TryCreateAsync(
                It.IsAny<PendingRegistrationData>(),
                It.IsAny<string>(),
                TimeSpan.FromMinutes(30),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(PendingRegistrationCreationResult.Created);
        context.RedisService
            .Setup(redis => redis.SetIfNotExistsAsync(
                It.IsAny<string>(),
                true,
                TimeSpan.FromSeconds(60),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await context.Service.InitiateRegistrationAsync(
            new InitiateRegistrationRequestDto("test@example.com"));

        result.IsSuccess.Should().BeTrue();
        result.Value.RequiresPassword.Should().BeFalse();
        context.EmailService.Verify(
            email => email.SendVerificationEmailAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task CompleteRegistrationAsync_RejectsExpiredRegistrationSession()
    {
        var context = CreateService();
        var (registration, token) = CreatePendingRegistration(verified: true);
        var expiredRegistration = registration with
        {
            RegistrationTokenExpiresAtUtc = DateTimeOffset.UtcNow.AddMinutes(-1)
        };
        context.PendingRegistrationStore
            .Setup(store => store.TryAcquireLockAsync(
                registration.RegistrationId,
                It.IsAny<string>(),
                It.IsAny<TimeSpan>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        context.PendingRegistrationStore
            .Setup(store => store.GetByIdAsync(
                registration.RegistrationId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expiredRegistration);

        var result = await context.Service.CompleteRegistrationAsync(
            CreateRequest(token));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be(
            ServiceErrors.EmailVerification.InvalidOrExpired.Code);
        context.GymRepository.Verify(
            repository => repository.Add(It.IsAny<Gym>()),
            Times.Never);
    }

    [Fact]
    public async Task CompleteRegistrationAsync_RejectsChangingVerifiedEmail()
    {
        var context = CreateService();
        var (registration, token) = CreatePendingRegistration(verified: true);
        ConfigureRegistrationSession(context, registration);

        var result = await context.Service.CompleteRegistrationAsync(
            CreateRequest(token, "changed@example.com"));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be(
            ServiceErrors.EmailVerification.InvalidOrExpired.Code);
        context.GymRepository.Verify(
            repository => repository.Add(It.IsAny<Gym>()),
            Times.Never);
    }

    [Fact]
    public async Task InitiateRegistrationAsync_AlreadyVerifiedEmailReturnsRequiresPassword()
    {
        var context = CreateService();
        context.PersonRepository
            .Setup(repository => repository.GetEmailVerificationStatusAsync(
                It.IsAny<Email>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await context.Service.InitiateRegistrationAsync(
            new InitiateRegistrationRequestDto("test@example.com"));

        result.IsSuccess.Should().BeTrue();
        result.Value.RequiresPassword.Should().BeTrue();
        context.EmailService.Verify(
            email => email.SendVerificationEmailAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
        context.PendingRegistrationStore.Verify(
            store => store.TryCreateAsync(
                It.IsAny<PendingRegistrationData>(),
                It.IsAny<string>(),
                It.IsAny<TimeSpan>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task InitiateRegistrationAsync_UnverifiedExistingEmailKeepsVerificationFlow()
    {
        var context = CreateService();
        var person = CreatePersonWithEmail("unverified@example.com");
        var user = CreateUserWithPerson(person);
        context.PersonRepository
            .Setup(repository => repository.GetEmailVerificationStatusAsync(
                It.IsAny<Email>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        context.UserRepository
            .Setup(repository => repository.GetByEmailForVerificationAsync(
                It.IsAny<Email>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        context.EmailService
            .Setup(email => email.SendVerificationEmailAsync(
                "unverified@example.com",
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var result = await context.Service.InitiateRegistrationAsync(
            new InitiateRegistrationRequestDto("unverified@example.com"));

        result.IsSuccess.Should().BeTrue();
        result.Value.RequiresPassword.Should().BeFalse();
        context.EmailService.Verify(
            email => email.SendVerificationEmailAsync(
                "unverified@example.com",
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task VerifyEmailAsync_ValidPendingTokenIssuesSessionWithoutCreatingAccount()
    {
        var context = CreateService();
        var (registration, token) = CreatePendingRegistration();
        PendingRegistrationData? updatedRegistration = null;
        context.PendingRegistrationStore
            .Setup(store => store.TryAcquireLockAsync(
                registration.RegistrationId,
                It.IsAny<string>(),
                It.IsAny<TimeSpan>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        context.PendingRegistrationStore
            .Setup(store => store.GetByIdAsync(
                registration.RegistrationId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(registration);
        context.PendingRegistrationStore
            .Setup(store => store.UpdateAsync(
                It.IsAny<PendingRegistrationData>(),
                It.IsAny<string>(),
                TimeSpan.FromMinutes(30),
                It.IsAny<CancellationToken>()))
            .Callback<PendingRegistrationData, string, TimeSpan, CancellationToken>(
                (updated, _, _, _) => updatedRegistration = updated)
            .ReturnsAsync(true);

        var result = await context.Service.VerifyEmailAsync(token);

        result.IsSuccess.Should().BeTrue();
        result.Value.RegistrationToken.Should().NotBeNullOrWhiteSpace();
        result.Value.Email.Should().Be("pending@example.com");
        updatedRegistration.Should().NotBeNull();
        updatedRegistration!.VerificationTokenHash.Should().BeEmpty();
        updatedRegistration.RegistrationTokenHash.Should().Be("test-token-hash");
        updatedRegistration.RegistrationTokenExpiresAtUtc.Should().NotBeNull();
        updatedRegistration.RegistrationTokenExpiresAtUtc!.Value.Should()
            .BeAfter(DateTimeOffset.UtcNow);
        context.GymRepository.Verify(
            repository => repository.Add(It.IsAny<Gym>()),
            Times.Never);
        context.PersonRepository.Verify(
            repository => repository.Add(It.IsAny<Person>()),
            Times.Never);
        context.UserRepository.Verify(
            repository => repository.Add(It.IsAny<User>()),
            Times.Never);
        context.UnitOfWork.Verify(
            work => work.BeginTransactionAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task CompleteRegistrationAsync_RejectsMissingVerifiedSession()
    {
        var context = CreateService();
        var (registration, token) = CreatePendingRegistration();
        context.PendingRegistrationStore
            .Setup(store => store.TryAcquireLockAsync(
                registration.RegistrationId,
                It.IsAny<string>(),
                It.IsAny<TimeSpan>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        context.PendingRegistrationStore
            .Setup(store => store.GetByIdAsync(
                registration.RegistrationId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(registration);

        var result = await context.Service.CompleteRegistrationAsync(
            CreateRequest(token));

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be(
            ServiceErrors.EmailVerification.InvalidOrExpired.Code);
        context.GymRepository.Verify(
            repository => repository.Add(It.IsAny<Gym>()),
            Times.Never);
        context.PersonRepository.Verify(
            repository => repository.Add(It.IsAny<Person>()),
            Times.Never);
        context.UserRepository.Verify(
            repository => repository.Add(It.IsAny<User>()),
            Times.Never);
        context.UnitOfWork.Verify(
            work => work.BeginTransactionAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task CompleteRegistrationAsync_ValidSessionCreatesAccountAndSignsIn()
    {
        var context = CreateService();
        var (pendingRegistration, registrationToken) =
            CreatePendingRegistration(verified: true);
        ConfigureRegistrationSession(context, pendingRegistration);

        var loginPerson = CreatePersonWithEmail("pending@example.com");
        loginPerson.VerifyEmail(DateTimeOffset.UtcNow);
        context.UserRepository
            .Setup(repository => repository.GetByUsernameAsync(
                It.IsAny<Username>(),
                It.IsAny<CancellationToken>(),
                It.IsAny<System.Linq.Expressions.Expression<Func<User, object>>[]>()))
            .ReturnsAsync(CreateUserWithPerson(loginPerson));

        var result = await context.Service.CompleteRegistrationAsync(
            CreateRequest(registrationToken));

        result.IsSuccess.Should().BeTrue();
        result.Value.Response.Email.Should().Be("pending@example.com");
        result.Value.Response.Username.Should().Be("testuser");
        context.GymRepository.Verify(
            repository => repository.Add(It.IsAny<Gym>()),
            Times.Once);
        context.PersonRepository.Verify(
            repository => repository.Add(It.Is<Person>(
                person => person.EmailVerified &&
                          person.Email!.Value == "pending@example.com")),
            Times.Once);
        context.UserRepository.Verify(
            repository => repository.Add(It.Is<User>(
                user => user.PasswordHash == "test-password-hash" &&
                        user.RoleId == Role.Constants.AdminRoleId)),
            Times.Once);
        context.UserRepository.Verify(
            repository => repository.GetByUsernameAsync(
                It.IsAny<Username>(),
                It.IsAny<CancellationToken>(),
                It.IsAny<System.Linq.Expressions.Expression<Func<User, object>>[]>()),
            Times.Once);
        context.UnitOfWork.Verify(
            work => work.CommitTransactionAsync(
                It.IsAny<IDbContextTransaction>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
        context.PendingRegistrationStore.Verify(
            store => store.CompleteAsync(
                pendingRegistration,
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task VerifyEmailAsync_LegacyAccountLinkStillVerifiesExistingAccount()
    {
        var context = CreateService();
        var person = CreatePersonWithEmail();
        context.RedisService
            .Setup(redis => redis.ConsumeEmailVerificationTokenAsync(
                "test-token-hash",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new EmailVerificationTokenData(
                7,
                HashEmail("test@example.com")));
        context.PersonRepository
            .Setup(repository => repository.GetByIdAsync(
                It.Is<Id>(id => id.Value == 7),
                It.IsAny<CancellationToken>(),
                It.IsAny<System.Linq.Expressions.Expression<Func<Person, object>>[]>()))
            .ReturnsAsync(person);

        var result = await context.Service.VerifyEmailAsync("legacy-token");

        result.IsSuccess.Should().BeTrue();
        result.Value.RegistrationToken.Should().BeNull();
        person.EmailVerified.Should().BeTrue();
        context.UnitOfWork.Verify(
            work => work.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    private static (
        AuthService Service,
        Mock<IPersonRepository> PersonRepository,
        Mock<IGymRepository> GymRepository,
        Mock<IUnitOfWork> UnitOfWork,
        Mock<IEmailService> EmailService,
        Mock<IUserRepository> UserRepository,
        Mock<IRedisService> RedisService,
        Mock<IEmailVerificationTokenHasher> EmailTokenHasher,
        Mock<IPendingRegistrationStore> PendingRegistrationStore,
        Mock<ITokenService> TokenService,
        Mock<IGoogleOAuthClient> GoogleOAuthClient) CreateService()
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
        var googleOAuthClient = new Mock<IGoogleOAuthClient>();
        var unitOfWork = new Mock<IUnitOfWork>();
        var transaction = new Mock<IDbContextTransaction>().Object;

        emailTokenHasher
            .Setup(hasher => hasher.Hash(It.IsAny<string>()))
            .Returns("test-token-hash");
        passwordHasher
            .Setup(hasher => hasher.Hash(It.IsAny<string>()))
            .Returns("test-password-hash");
        passwordHasher
            .Setup(hasher => hasher.Verify(
                It.IsAny<string>(),
                It.IsAny<string>()))
            .Returns(true);
        refreshTokenHasher
            .Setup(hasher => hasher.Hash(It.IsAny<string>()))
            .Returns("test-refresh-hash");
        personRepository
            .Setup(repository => repository.GetEmailVerificationStatusAsync(
                It.IsAny<Email>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((bool?)null);
        userRepository
            .Setup(repository => repository.UsernameExists(
                It.IsAny<Username>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        redisService
            .Setup(redis => redis.SetIfNotExistsAsync(
                It.IsAny<string>(),
                true,
                TimeSpan.FromSeconds(60),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        redisService
            .Setup(redis => redis.TryIncrementIfBelowLimitAsync(
                It.IsAny<string>(),
                5,
                TimeSpan.FromHours(1),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        unitOfWork
            .Setup(work => work.BeginTransactionAsync(
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(transaction);
        unitOfWork
            .Setup(work => work.SaveChangesAsync(
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        unitOfWork
            .Setup(work => work.CommitTransactionAsync(
                transaction,
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        unitOfWork
            .Setup(work => work.RollbackTransactionAsync(
                transaction,
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        tokenService
            .Setup(service => service.CreateAccessToken(It.IsAny<User>()))
            .Returns(new GeneratedAccessToken(
                "access-token",
                DateTimeOffset.UtcNow.AddMinutes(5)));
        tokenService
            .Setup(service => service.CreateRefreshToken())
            .Returns(new GeneratedRefreshToken(
                "refresh-token",
                "generated-refresh-hash",
                DateTimeOffset.UtcNow.AddHours(1)));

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
            googleOAuthClient.Object);

        return (
            service,
            personRepository,
            gymRepository,
            unitOfWork,
            emailService,
            userRepository,
            redisService,
            emailTokenHasher,
            pendingRegistrationStore,
            tokenService,
            googleOAuthClient);
    }

    [Fact]
    public async Task LoginWithGoogleAsync_ExistingActiveUser_AuthenticatesAndIssuesTokens()
    {
        var context = CreateService();
        var person = CreatePersonWithEmail("google@example.com");
        person.VerifyEmail(DateTimeOffset.UtcNow);
        var user = CreateUserWithPerson(person);

        context.GoogleOAuthClient
            .Setup(client => client.ExchangeAuthorizationCodeAsync(
                "valid-code",
                "http://localhost:5173/auth/google/callback",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GoogleUserInfoDto("google@example.com", true, "Test User"));
        context.UserRepository
            .Setup(repo => repo.GetByEmailAsync(
                It.IsAny<Email>(),
                It.IsAny<CancellationToken>(),
                It.IsAny<System.Linq.Expressions.Expression<Func<User, object>>[]>()))
            .ReturnsAsync(user);

        var result = await context.Service.LoginWithGoogleAsync(
            new GoogleLoginRequestDto(
                "valid-code",
                RememberMe: true,
                RedirectUri: "http://localhost:5173/auth/google/callback"));

        result.IsSuccess.Should().BeTrue();
        result.Value.Response.Status.Should().Be(GoogleAuthResponseDto.AuthenticatedStatus);
        result.Value.Response.Auth.Should().NotBeNull();
        result.Value.Response.Auth!.AccessToken.Should().Be("access-token");
        result.Value.RefreshToken.Should().Be("refresh-token");
        result.Value.RememberMe.Should().BeTrue();
    }

    [Fact]
    public async Task LoginWithGoogleAsync_NewUser_ReturnsRegistrationRequiredWithToken()
    {
        var context = CreateService();
        context.GoogleOAuthClient
            .Setup(client => client.ExchangeAuthorizationCodeAsync(
                "valid-code",
                "postmessage",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GoogleUserInfoDto("newgoogle@example.com", true, "New User"));
        context.UserRepository
            .Setup(repo => repo.GetByEmailAsync(
                It.IsAny<Email>(),
                It.IsAny<CancellationToken>(),
                It.IsAny<System.Linq.Expressions.Expression<Func<User, object>>[]>()))
            .ReturnsAsync((User?)null);
        context.PendingRegistrationStore
            .Setup(store => store.GetByEmailHashAsync(
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((PendingRegistrationData?)null);
        context.PendingRegistrationStore
            .Setup(store => store.TryCreateAsync(
                It.IsAny<PendingRegistrationData>(),
                It.IsAny<string>(),
                TimeSpan.FromMinutes(30),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(PendingRegistrationCreationResult.Created);

        var result = await context.Service.LoginWithGoogleAsync(
            new GoogleLoginRequestDto("valid-code"));

        result.IsSuccess.Should().BeTrue();
        result.Value.Response.Status.Should().Be(GoogleAuthResponseDto.RegistrationRequiredStatus);
        result.Value.Response.Email.Should().Be("newgoogle@example.com");
        result.Value.Response.RegistrationToken.Should().NotBeNullOrWhiteSpace();
        result.Value.RefreshToken.Should().BeNull();
    }

    [Fact]
    public async Task LoginWithGoogleAsync_InvalidCode_ReturnsFailure()
    {
        var context = CreateService();
        context.GoogleOAuthClient
            .Setup(client => client.ExchangeAuthorizationCodeAsync(
                "bad-code",
                "postmessage",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(GYM.Domain.Shared.Result.Failure<GoogleUserInfoDto>(ServiceErrors.GoogleAuth.InvalidCode));

        var result = await context.Service.LoginWithGoogleAsync(
            new GoogleLoginRequestDto("bad-code"));

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(ServiceErrors.GoogleAuth.InvalidCode);
    }

    private static void ConfigureRegistrationSession(
        (
            AuthService Service,
            Mock<IPersonRepository> PersonRepository,
            Mock<IGymRepository> GymRepository,
            Mock<IUnitOfWork> UnitOfWork,
            Mock<IEmailService> EmailService,
            Mock<IUserRepository> UserRepository,
            Mock<IRedisService> RedisService,
            Mock<IEmailVerificationTokenHasher> EmailTokenHasher,
            Mock<IPendingRegistrationStore> PendingRegistrationStore,
            Mock<ITokenService> TokenService,
            Mock<IGoogleOAuthClient> GoogleOAuthClient) context,
        PendingRegistrationData registration)
    {
        context.PendingRegistrationStore
            .Setup(store => store.TryAcquireLockAsync(
                registration.RegistrationId,
                It.IsAny<string>(),
                It.IsAny<TimeSpan>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        context.PendingRegistrationStore
            .Setup(store => store.GetByIdAsync(
                registration.RegistrationId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(registration);
        context.PendingRegistrationStore
            .Setup(store => store.CompleteAsync(
                registration,
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        context.GymRepository
            .Setup(repository => repository.Add(It.IsAny<Gym>()))
            .Callback<Gym>(gym => SetEntityId(gym, 21));
        context.PersonRepository
            .Setup(repository => repository.Add(It.IsAny<Person>()))
            .Callback<Person>(person => SetEntityId(person, 31));
    }

    private static (PendingRegistrationData Registration, string Token)
        CreatePendingRegistration(bool verified = false)
    {
        var registrationId = Guid.NewGuid();
        var token = CreatePendingToken(registrationId);
        return (
            new PendingRegistrationData(
                registrationId,
                "pending@example.com",
                HashEmail("pending@example.com"),
                verified ? string.Empty : "test-token-hash",
                verified ? "test-token-hash" : null,
                verified ? DateTimeOffset.UtcNow.AddMinutes(10) : null),
            token);
    }

    private static RegisterRequestDto CreateRequest(
        string registrationToken,
        string email = "pending@example.com") =>
        new(
            registrationToken,
            new PersonRegistrationDto(
                "Test User",
                "+1234567890",
                email,
                new DateOnly(1990, 1, 1),
                Gender.Male,
                null),
            new UserRegistrationDto("testuser", "VerySecurePassword123!"),
            true);

    private static Person CreatePersonWithEmail(
        string email = "test@example.com")
    {
        var person = Person.Create(
            Id.FromDatabase(7),
            "Test User",
            Phone.Create("+1234567890").Value,
            Email.Create(email).Value,
            DateOfBirth.Create(new DateOnly(1990, 1, 1)).Value,
            Gender.Male,
            null).Value;
        SetEntityId(person, 7);
        return person;
    }

    private static User CreateUserWithPerson(Person person)
    {
        var user = User.Create(
            person.Id,
            Username.Create("testuser").Value,
            "test-password-hash",
            Role.Constants.AdminRoleId).Value;
        SetEntityId(user, 8);
        typeof(User).GetProperty(nameof(User.Person))!.SetValue(user, person);
        return user;
    }

    private static void SetEntityId(Entity entity, int id) =>
        typeof(Entity).GetProperty(nameof(Entity.Id))!
            .SetValue(entity, Id.FromDatabase(id));

    private static string CreatePendingToken(Guid registrationId)
    {
        var tokenBytes = new byte[48];
        registrationId.ToByteArray().CopyTo(tokenBytes, 0);
        RandomNumberGenerator.Fill(tokenBytes.AsSpan(16));
        return Convert.ToBase64String(tokenBytes)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
    }

    private static string HashEmail(string email) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(email)));
}
