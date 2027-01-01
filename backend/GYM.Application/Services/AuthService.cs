using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using GYM.Application.Abstractions.Caching;
using GYM.Application.Abstractions.Hashing;
using GYM.Application.DTOs.Authentication;
using GYM.Application.Errors;
using GYM.Application.Helpers;
using GYM.Application.ServicesInterfaces;
using GYM.Domain.Abstractions;
using GYM.Domain.Entities;
using GYM.Domain.Errors;
using GYM.Domain.Repositories;
using GYM.Domain.Shared;
using GYM.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;

namespace GYM.Application.Services;

public sealed class AuthService : IAuthService
{
    private readonly IGymRepository _gymRepo;
    private readonly IEmailService _emailService;
    private readonly IEmailVerificationTokenHasher _emailVerificationTokenHasher;
    private readonly IRedisService _redisService;
    private readonly IPendingRegistrationStore _pendingRegistrationStore;
    private readonly ILogger<AuthService> _logger;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IPersonRepository _personRepo;
    private readonly IRefreshTokenHasher _refreshTokenHasher;
    private readonly IRefreshTokenRepository _refreshTokenRepo;
    private readonly ITokenService _tokenService;
    private readonly IGoogleOAuthClient _googleOAuthClient;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserRepository _userRepo;

    private static readonly TimeSpan EmailVerificationResendCooldown =
        TimeSpan.FromSeconds(60);
    private static readonly TimeSpan EmailVerificationResendWindow =
        TimeSpan.FromHours(1);
    private static readonly TimeSpan RegistrationSessionLifetime =
        TimeSpan.FromMinutes(15);
    private static readonly TimeSpan PasswordResetTokenLifetime =
        TimeSpan.FromMinutes(15);
    private static readonly TimeSpan PasswordResetResendCooldown =
        TimeSpan.FromSeconds(60);
    private static readonly TimeSpan PasswordResetResendWindow =
        TimeSpan.FromHours(1);
    private const int MaxEmailVerificationResendAttempts = 5;
    private const int MaxPasswordResetResendAttempts = 5;

    public AuthService(
        IGymRepository gymRepo,
        IEmailService emailService,
        IEmailVerificationTokenHasher emailVerificationTokenHasher,
        IRedisService redisService,
        IPendingRegistrationStore pendingRegistrationStore,
        IPersonRepository personRepo,
        IUserRepository userRepo,
        IPasswordHasher passwordHasher,
        IRefreshTokenHasher refreshTokenHasher,
        ITokenService tokenService,
        IRefreshTokenRepository refreshTokenRepo,
        ILogger<AuthService> logger,
        IUnitOfWork unitOfWork,
        IGoogleOAuthClient googleOAuthClient)
    {
        _gymRepo = gymRepo;
        _emailService = emailService;
        _emailVerificationTokenHasher = emailVerificationTokenHasher;
        _redisService = redisService;
        _pendingRegistrationStore = pendingRegistrationStore;
        _personRepo = personRepo;
        _userRepo = userRepo;
        _passwordHasher = passwordHasher;
        _refreshTokenHasher = refreshTokenHasher;
        _tokenService = tokenService;
        _refreshTokenRepo = refreshTokenRepo;
        _logger = logger;
        _unitOfWork = unitOfWork;
        _googleOAuthClient = googleOAuthClient;
    }

    public async Task<Result<InitiateRegistrationResponseDto>> InitiateRegistrationAsync(
        InitiateRegistrationRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var emailResult = Email.Create(request.Email);
        if (emailResult.IsFailure)
            return Result.Failure<InitiateRegistrationResponseDto>(emailResult.Error);

        var email = emailResult.Value.Value;
        var emailHash = HashEmail(email);
        var emailVerificationStatus =
            await _personRepo.GetEmailVerificationStatusAsync(
                emailResult.Value,
                cancellationToken);

        if (emailVerificationStatus is true)
            return Result.Success(new InitiateRegistrationResponseDto(RequiresPassword: true));

        if (emailVerificationStatus is false)
        {
            var resendResult = await ResendEmailVerificationAsync(
                email,
                cancellationToken);

            return resendResult.IsSuccess || IsResendThrottled(resendResult)
                ? Result.Success(new InitiateRegistrationResponseDto(RequiresPassword: false))
                : Result.Failure<InitiateRegistrationResponseDto>(resendResult.Error);
        }

        var existingPendingRegistration =
            await _pendingRegistrationStore.GetByEmailHashAsync(
                emailHash,
                cancellationToken);

        if (existingPendingRegistration is not null)
        {
            var resendResult = await ResendPendingRegistrationVerificationAsync(
                existingPendingRegistration,
                email,
                cancellationToken);

            return resendResult.IsSuccess || IsResendThrottled(resendResult)
                ? Result.Success(new InitiateRegistrationResponseDto(RequiresPassword: false))
                : Result.Failure<InitiateRegistrationResponseDto>(resendResult.Error);
        }

        var (registrationId, rawVerificationToken) = CreateRegistrationToken();
        var lockId = Guid.NewGuid().ToString("N", CultureInfo.InvariantCulture);
        var pendingRegistration = new PendingRegistrationData(
            registrationId,
            email,
            emailHash,
            _emailVerificationTokenHasher.Hash(rawVerificationToken));

        var createResult = await _pendingRegistrationStore.TryCreateAsync(
            pendingRegistration,
            lockId,
            Person.Constants.EmailVerificationTokenLifetime,
            cancellationToken);

        if (createResult == PendingRegistrationCreationResult.EmailAlreadyPending)
            return Result.Success(new InitiateRegistrationResponseDto(RequiresPassword: false));

        try
        {
            var resendIdentity = GetPendingResendIdentity(emailHash);
            var cooldownAcquired = await _redisService.SetIfNotExistsAsync(
                GetResendCooldownKey(resendIdentity),
                true,
                EmailVerificationResendCooldown,
                cancellationToken);
            if (!cooldownAcquired)
                return Result.Success(new InitiateRegistrationResponseDto(RequiresPassword: false));

            var attemptAllowed = await _redisService.TryIncrementIfBelowLimitAsync(
                GetResendAttemptsKey(resendIdentity),
                MaxEmailVerificationResendAttempts,
                EmailVerificationResendWindow,
                cancellationToken);
            if (!attemptAllowed)
                return Result.Success(new InitiateRegistrationResponseDto(RequiresPassword: false));

            try
            {
                await _emailService.SendVerificationEmailAsync(
                    email,
                    rawVerificationToken,
                    cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Verification email delivery failed for pending registration {RegistrationId}.",
                    registrationId);
                throw;
            }

            return Result.Success(new InitiateRegistrationResponseDto(RequiresPassword: false));
        }
        finally
        {
            await ReleasePendingRegistrationLockAsync(registrationId, lockId);
        }
    }

    public async Task<Result<VerifyEmailResponseDto>> VerifyEmailAsync(
        string token,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(token))
            return Result.Failure<VerifyEmailResponseDto>(
                ServiceErrors.EmailVerification.InvalidOrExpired);

        return TryParsePendingRegistrationId(token, out var registrationId)
            ? await VerifyPendingRegistrationAsync(
                registrationId,
                token,
                cancellationToken)
            : await VerifyExistingAccountEmailAsync(token, cancellationToken);
    }

    public async Task<Result<AuthResultDto>> CompleteRegistrationAsync(
        RegisterRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (!TryParsePendingRegistrationId(
                request.RegistrationToken,
                out var registrationId))
        {
            return Result.Failure<AuthResultDto>(
                ServiceErrors.EmailVerification.InvalidOrExpired);
        }

        var lockId = Guid.NewGuid().ToString("N", CultureInfo.InvariantCulture);
        if (!await _pendingRegistrationStore.TryAcquireLockAsync(
                registrationId,
                lockId,
                Person.Constants.EmailVerificationTokenLifetime,
                cancellationToken))
        {
            return Result.Failure<AuthResultDto>(
                ServiceErrors.EmailVerification.InvalidOrExpired);
        }

        var lockHeld = true;
        try
        {
            var registration = await _pendingRegistrationStore.GetByIdAsync(
                registrationId,
                cancellationToken);
            var tokenHash = _emailVerificationTokenHasher.Hash(
                request.RegistrationToken);
            var now = DateTimeOffset.UtcNow;

            if (registration is null ||
                registration.RegistrationTokenHash is null ||
                registration.RegistrationTokenExpiresAtUtc <= now ||
                !HashesMatch(registration.RegistrationTokenHash, tokenHash))
            {
                return Result.Failure<AuthResultDto>(
                    ServiceErrors.EmailVerification.InvalidOrExpired);
            }

            var emailResult = Email.Create(registration.Email);
            var submittedEmailResult = Email.Create(request.Person.Email);
            if (emailResult.IsFailure ||
                submittedEmailResult.IsFailure ||
                HashEmail(emailResult.Value.Value) != registration.EmailHash ||
                !HashesMatch(
                    HashEmail(registration.Email),
                    HashEmail(submittedEmailResult.Value.Value)))
            {
                return Result.Failure<AuthResultDto>(
                    ServiceErrors.EmailVerification.InvalidOrExpired);
            }

            List<Error> errors = [];
            var fullName = request.Person.FullName?.Trim() ?? string.Empty;
            var address = string.IsNullOrWhiteSpace(request.Person.Address)
                ? null
                : request.Person.Address.Trim();
            var phoneResult = Phone.Create(request.Person.Phone);
            if (phoneResult.IsFailure)
                errors.Add(phoneResult.Error);

            var dateOfBirthResult = DateOfBirth.Create(
                request.Person.DateOfBirth);
            if (dateOfBirthResult.IsFailure)
                errors.Add(dateOfBirthResult.Error);

            var personValidation = Person.Validate(
                fullName,
                request.Person.Gender,
                address);
            if (personValidation.IsFailure)
                errors.Add(personValidation.Error);

            var usernameResult = Username.Create(request.User.Username);
            if (usernameResult.IsFailure)
            {
                errors.Add(usernameResult.Error);
            }
            else if (await _userRepo.UsernameExists(
                         usernameResult.Value,
                         cancellationToken))
            {
                errors.Add(ServiceErrors.AuthService.UsernameAlreadyExists);
            }

            var passwordValidationError =
                PasswordHelper.Validate(request.User.Password);
            if (passwordValidationError != Error.None)
                errors.Add(passwordValidationError);

            if (!request.AcceptTerms)
                errors.Add(ServiceErrors.AuthService.TermsNotAccepted);

            if (errors.Count > 0)
                return Result.Failure<AuthResultDto>(
                    new ValidationErrors(errors.ToArray()));

            var emailVerificationStatus =
                await _personRepo.GetEmailVerificationStatusAsync(
                    emailResult.Value,
                    cancellationToken);
            if (emailVerificationStatus is not null)
            {
                return Result.Failure<AuthResultDto>(
                    ServiceErrors.AuthService.EmailAlreadyExists);
            }

            var gymResult = Gym.Create(null);
            if (gymResult.IsFailure)
                return Result.Failure<AuthResultDto>(gymResult.Error);

            IDbContextTransaction? transaction = null;
            try
            {
                transaction = await _unitOfWork.BeginTransactionAsync(
                    cancellationToken);
                _gymRepo.Add(gymResult.Value);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                var personResult = Person.Create(
                    gymResult.Value.Id,
                    fullName,
                    phoneResult.Value,
                    emailResult.Value,
                    dateOfBirthResult.Value,
                    request.Person.Gender,
                    address);
                if (personResult.IsFailure)
                {
                    await _unitOfWork.RollbackTransactionAsync(
                        transaction,
                        cancellationToken);
                    return Result.Failure<AuthResultDto>(personResult.Error);
                }

                var verificationResult =
                    personResult.Value.VerifyEmail(now);
                if (verificationResult.IsFailure)
                {
                    await _unitOfWork.RollbackTransactionAsync(
                        transaction,
                        cancellationToken);
                    return Result.Failure<AuthResultDto>(
                        verificationResult.Error);
                }

                _personRepo.Add(personResult.Value);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                var userResult = User.Create(
                    personResult.Value.Id,
                    usernameResult.Value,
                    _passwordHasher.Hash(request.User.Password),
                    Role.Constants.AdminRoleId);
                if (userResult.IsFailure)
                {
                    await _unitOfWork.RollbackTransactionAsync(
                        transaction,
                        cancellationToken);
                    return Result.Failure<AuthResultDto>(userResult.Error);
                }

                _userRepo.Add(userResult.Value);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(
                    transaction,
                    cancellationToken);
            }
            catch (DbUpdateException)
            {
                if (transaction is not null)
                {
                    await _unitOfWork.RollbackTransactionAsync(
                        transaction,
                        CancellationToken.None);
                }

                _logger.LogError(
                    "Database failure while completing pending registration {RegistrationId}.",
                    registrationId);
                return Result.Failure<AuthResultDto>(
                    ServiceErrors.Common.Unexpected);
            }
            catch
            {
                if (transaction is not null)
                {
                    await _unitOfWork.RollbackTransactionAsync(
                        transaction,
                        CancellationToken.None);
                }

                throw;
            }

            lockHeld = !await CompletePendingRegistrationAsync(
                registration,
                lockId,
                cancellationToken);
            if (lockHeld)
            {
                return Result.Failure<AuthResultDto>(
                    ServiceErrors.Common.Unexpected);
            }

            return await LoginAsync(
                new LoginRequestDto(
                    request.User.Username,
                    request.User.Password),
                cancellationToken);
        }
        finally
        {
            if (lockHeld)
                await ReleasePendingRegistrationLockAsync(registrationId, lockId);
        }
    }

    public async Task<Result> ResendEmailVerificationAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        var emailResult = Email.Create(email);
        if (emailResult.IsFailure)
            return Result.Failure(emailResult.Error);

        var emailHash = HashEmail(emailResult.Value.Value);
        var pendingRegistration =
            await _pendingRegistrationStore.GetByEmailHashAsync(
                emailHash,
                cancellationToken);

        if (pendingRegistration is not null)
        {
            return await ResendPendingRegistrationVerificationAsync(
                pendingRegistration,
                emailResult.Value.Value,
                cancellationToken);
        }

        var user = await _userRepo.GetByEmailForVerificationAsync(
            emailResult.Value,
            cancellationToken);

        var person = user?.Person;
        if (person?.Email is null || person.EmailVerified)
            return Result.Success();

        var resendIdentity = person.Id.Value.ToString(CultureInfo.InvariantCulture);
        var cooldownAcquired = await _redisService.SetIfNotExistsAsync(
            GetResendCooldownKey(resendIdentity),
            true,
            EmailVerificationResendCooldown,
            cancellationToken);

        if (!cooldownAcquired)
        {
            return Result.Failure(
                DomainErrors.Entities.Person.EmailVerification.ResendTooSoon);
        }

        var attemptAllowed = await _redisService.TryIncrementIfBelowLimitAsync(
            GetResendAttemptsKey(resendIdentity),
            MaxEmailVerificationResendAttempts,
            EmailVerificationResendWindow,
            cancellationToken);

        if (!attemptAllowed)
        {
            return Result.Failure(
                DomainErrors.Entities.Person.EmailVerification.ResendLimitExceeded);
        }

        var rawVerificationToken = CreateLegacyVerificationToken();
        await _redisService.StoreEmailVerificationTokenAsync(
            person.Id.Value,
            _emailVerificationTokenHasher.Hash(rawVerificationToken),
            HashEmail(person.Email.Value),
            Person.Constants.EmailVerificationTokenLifetime,
            cancellationToken);

        try
        {
            await _emailService.SendVerificationEmailAsync(
                person.Email.Value,
                rawVerificationToken,
                cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Verification email resend failed for an existing account.");
            throw;
        }

        return Result.Success();
    }

    private async Task<Result> ResendPendingRegistrationVerificationAsync(
        PendingRegistrationData pendingRegistration,
        string email,
        CancellationToken cancellationToken)
    {
        var registrationId = pendingRegistration.RegistrationId;
        var lockId = Guid.NewGuid().ToString("N", CultureInfo.InvariantCulture);

        if (!await _pendingRegistrationStore.TryAcquireLockAsync(
                registrationId,
                lockId,
                Person.Constants.EmailVerificationTokenLifetime,
                cancellationToken))
        {
            return Result.Failure(
                DomainErrors.Entities.Person.EmailVerification.ResendTooSoon);
        }

        try
        {
            var currentRegistration = await _pendingRegistrationStore.GetByIdAsync(
                registrationId,
                cancellationToken);

            if (currentRegistration is null ||
                !string.Equals(currentRegistration.Email, email, StringComparison.Ordinal) ||
                !string.Equals(
                    currentRegistration.EmailHash,
                    HashEmail(email),
                    StringComparison.Ordinal))
            {
                return Result.Success();
            }

            var resendIdentity = GetPendingResendIdentity(
                currentRegistration.EmailHash);
            var cooldownAcquired = await _redisService.SetIfNotExistsAsync(
                GetResendCooldownKey(resendIdentity),
                true,
                EmailVerificationResendCooldown,
                cancellationToken);

            if (!cooldownAcquired)
            {
                return Result.Failure(
                    DomainErrors.Entities.Person.EmailVerification.ResendTooSoon);
            }

            var attemptAllowed = await _redisService.TryIncrementIfBelowLimitAsync(
                GetResendAttemptsKey(resendIdentity),
                MaxEmailVerificationResendAttempts,
                EmailVerificationResendWindow,
                cancellationToken);

            if (!attemptAllowed)
            {
                return Result.Failure(
                    DomainErrors.Entities.Person.EmailVerification.ResendLimitExceeded);
            }

            var rawVerificationToken =
                CreateRegistrationToken(registrationId).Token;
            var updatedRegistration = currentRegistration with
            {
                VerificationTokenHash =
                    _emailVerificationTokenHasher.Hash(rawVerificationToken),
                RegistrationTokenHash = null,
                RegistrationTokenExpiresAtUtc = null
            };

            if (!await _pendingRegistrationStore.UpdateAsync(
                    updatedRegistration,
                    lockId,
                    Person.Constants.EmailVerificationTokenLifetime,
                    cancellationToken))
            {
                return Result.Success();
            }

            try
            {
                await _emailService.SendVerificationEmailAsync(
                    currentRegistration.Email,
                    rawVerificationToken,
                    cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Verification email resend failed for pending registration {RegistrationId}.",
                    registrationId);
                throw;
            }

            return Result.Success();
        }
        finally
        {
            await ReleasePendingRegistrationLockAsync(registrationId, lockId);
        }
    }

    private async Task<Result<VerifyEmailResponseDto>> VerifyPendingRegistrationAsync(
        Guid registrationId,
        string rawToken,
        CancellationToken cancellationToken)
    {
        var lockId = Guid.NewGuid().ToString("N", CultureInfo.InvariantCulture);
        if (!await _pendingRegistrationStore.TryAcquireLockAsync(
                registrationId,
                lockId,
                Person.Constants.EmailVerificationTokenLifetime,
                cancellationToken))
        {
            return Result.Failure<VerifyEmailResponseDto>(
                ServiceErrors.EmailVerification.InvalidOrExpired);
        }

        try
        {
            var registration = await _pendingRegistrationStore.GetByIdAsync(
                registrationId,
                cancellationToken);
            var tokenHash = _emailVerificationTokenHasher.Hash(rawToken);

            if (registration is null ||
                registration.RegistrationTokenHash is not null ||
                !HashesMatch(registration.VerificationTokenHash, tokenHash) ||
                !string.Equals(
                    registration.EmailHash,
                    HashEmail(registration.Email),
                    StringComparison.Ordinal))
            {
                return Result.Failure<VerifyEmailResponseDto>(
                    ServiceErrors.EmailVerification.InvalidOrExpired);
            }

            var emailResult = Email.Create(registration.Email);
            if (emailResult.IsFailure)
            {
                return Result.Failure<VerifyEmailResponseDto>(
                    ServiceErrors.EmailVerification.InvalidOrExpired);
            }

            var (sessionRegistrationId, rawRegistrationToken) =
                CreateRegistrationToken(registrationId);
            var tokenExpiresAtUtc = DateTimeOffset.UtcNow +
                                    RegistrationSessionLifetime;
            var verifiedRegistration = registration with
            {
                VerificationTokenHash = string.Empty,
                RegistrationTokenHash = _emailVerificationTokenHasher.Hash(
                    rawRegistrationToken),
                RegistrationTokenExpiresAtUtc = tokenExpiresAtUtc
            };

            if (sessionRegistrationId != registrationId ||
                !await _pendingRegistrationStore.UpdateAsync(
                    verifiedRegistration,
                    lockId,
                    Person.Constants.EmailVerificationTokenLifetime,
                    cancellationToken))
            {
                return Result.Failure<VerifyEmailResponseDto>(
                    ServiceErrors.EmailVerification.InvalidOrExpired);
            }

            return Result.Success(new VerifyEmailResponseDto(
                rawRegistrationToken,
                emailResult.Value.Value));
        }
        finally
        {
            await ReleasePendingRegistrationLockAsync(registrationId, lockId);
        }
    }

    private async Task<Result<VerifyEmailResponseDto>> VerifyExistingAccountEmailAsync(
        string token,
        CancellationToken cancellationToken)
    {
        var tokenData = await _redisService.ConsumeEmailVerificationTokenAsync(
            _emailVerificationTokenHasher.Hash(token),
            cancellationToken);

        if (tokenData is null)
            return Result.Failure<VerifyEmailResponseDto>(
                ServiceErrors.EmailVerification.InvalidOrExpired);

        var person = await _personRepo.GetByIdAsync(
            Id.FromDatabase(tokenData.PersonId),
            cancellationToken);

        if (person?.Email is null ||
            person.EmailVerified ||
            !string.Equals(
                tokenData.EmailHash,
                HashEmail(person.Email.Value),
                StringComparison.Ordinal))
        {
            return Result.Failure<VerifyEmailResponseDto>(
                ServiceErrors.EmailVerification.InvalidOrExpired);
        }

        var verificationResult = person.VerifyEmail(DateTimeOffset.UtcNow);
        if (verificationResult.IsFailure)
            return Result.Failure<VerifyEmailResponseDto>(
                ServiceErrors.EmailVerification.InvalidOrExpired);

        try
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Result.Failure<VerifyEmailResponseDto>(
                ServiceErrors.EmailVerification.InvalidOrExpired);
        }

        return Result.Success(new VerifyEmailResponseDto(null, null));
    }

    private async Task<bool> CompletePendingRegistrationAsync(
        PendingRegistrationData registration,
        string lockId,
        CancellationToken cancellationToken)
    {
        try
        {
            var completed = await _pendingRegistrationStore.CompleteAsync(
                registration,
                lockId,
                cancellationToken);

            if (!completed)
            {
                _logger.LogWarning(
                    "Pending registration cleanup did not complete for {RegistrationId}.",
                    registration.RegistrationId);
            }

            return completed;
        }
        catch
        {
            _logger.LogWarning(
                "Pending registration cleanup failed for {RegistrationId}; Redis TTL will expire the temporary data.",
                registration.RegistrationId);
            return false;
        }
    }

    private async Task ReleasePendingRegistrationLockAsync(
        Guid registrationId,
        string lockId)
    {
        try
        {
            await _pendingRegistrationStore.ReleaseLockAsync(
                registrationId,
                lockId,
                CancellationToken.None);
        }
        catch
        {
            _logger.LogWarning(
                "Could not release the pending registration lock for {RegistrationId}; it will expire automatically.",
                registrationId);
        }
    }

    private static bool IsResendThrottled(Result result) =>
        result.IsFailure &&
        (result.Error == DomainErrors.Entities.Person.EmailVerification.ResendTooSoon ||
         result.Error == DomainErrors.Entities.Person.EmailVerification.ResendLimitExceeded);

    private static (Guid RegistrationId, string Token) CreateRegistrationToken() =>
        CreateRegistrationToken(Guid.NewGuid());

    private static (Guid RegistrationId, string Token) CreateRegistrationToken(
        Guid registrationId)
    {
        var tokenBytes = new byte[48];
        registrationId.ToByteArray().CopyTo(tokenBytes, 0);
        RandomNumberGenerator.Fill(tokenBytes.AsSpan(16));

        return (
            registrationId,
            Convert.ToBase64String(tokenBytes)
                .TrimEnd('=')
                .Replace('+', '-')
                .Replace('/', '_'));
    }

    private static string CreateLegacyVerificationToken() =>
        Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');

    private static bool TryParsePendingRegistrationId(
        string token,
        out Guid registrationId)
    {
        registrationId = Guid.Empty;
        if (token.Length != 64)
            return false;

        var base64Token = token.Replace('-', '+').Replace('_', '/');
        Span<byte> tokenBytes = stackalloc byte[48];
        if (!Convert.TryFromBase64String(
                base64Token,
                tokenBytes,
                out var bytesWritten) ||
            bytesWritten != tokenBytes.Length)
        {
            return false;
        }

        registrationId = new Guid(tokenBytes[..16]);
        return registrationId != Guid.Empty;
    }

    private static bool HashesMatch(string expected, string actual)
    {
        var expectedBytes = Encoding.UTF8.GetBytes(expected);
        var actualBytes = Encoding.UTF8.GetBytes(actual);

        return expectedBytes.Length == actualBytes.Length &&
               CryptographicOperations.FixedTimeEquals(
                   expectedBytes,
                   actualBytes);
    }

    private static string HashEmail(string email) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(email)));

    private static string GetResendCooldownKey(string registrationId) =>
        $"auth:email-verification:resend-cooldown:{registrationId}";

    private static string GetResendAttemptsKey(string registrationId) =>
        $"auth:email-verification:resend-attempts:{registrationId}";

    private static string GetPendingResendIdentity(string emailHash) =>
        $"pending-email:{emailHash}";

    private static string GetPasswordResetCooldownKey(string emailHash) =>
        $"auth:password-reset:resend-cooldown:{emailHash}";

    private static string GetPasswordResetAttemptsKey(string emailHash) =>
        $"auth:password-reset:resend-attempts:{emailHash}";

    public async Task<Result> RequestPasswordResetAsync(
        ForgotPasswordRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var emailResult = Email.Create(request.Email);
        if (emailResult.IsFailure)
            return Result.Failure(emailResult.Error);

        var email = emailResult.Value.Value;
        var emailHash = HashEmail(email);

        var cooldownAcquired = await _redisService.SetIfNotExistsAsync(
            GetPasswordResetCooldownKey(emailHash),
            true,
            PasswordResetResendCooldown,
            cancellationToken);

        if (!cooldownAcquired)
            return Result.Failure(ServiceErrors.PasswordReset.ResendTooSoon);

        var attemptAllowed = await _redisService.TryIncrementIfBelowLimitAsync(
            GetPasswordResetAttemptsKey(emailHash),
            MaxPasswordResetResendAttempts,
            PasswordResetResendWindow,
            cancellationToken);

        if (!attemptAllowed)
            return Result.Failure(ServiceErrors.PasswordReset.ResendLimitExceeded);

        var user = await _userRepo.GetByEmailForVerificationAsync(
            emailResult.Value,
            cancellationToken);

        if (user is null || !user.IsActive || user.Person?.EmailVerified != true)
            return Result.Success();

        var rawToken = CreateLegacyVerificationToken();
        var tokenHash = _emailVerificationTokenHasher.Hash(rawToken);

        await _redisService.StorePasswordResetTokenAsync(
            user.Id.Value,
            tokenHash,
            PasswordResetTokenLifetime,
            cancellationToken);

        try
        {
            await _emailService.SendPasswordResetEmailAsync(
                email,
                rawToken,
                cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Password reset email delivery failed for user {UserId}.",
                user.Id.Value);
            throw;
        }

        return Result.Success();
    }

    public async Task<Result> ValidatePasswordResetTokenAsync(
        string token,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(token))
            return Result.Failure(ServiceErrors.PasswordReset.InvalidOrExpired);

        var tokenHash = _emailVerificationTokenHasher.Hash(token);
        var userId = await _redisService.GetPasswordResetTokenUserIdAsync(
            tokenHash,
            cancellationToken);

        return userId is not null
            ? Result.Success()
            : Result.Failure(ServiceErrors.PasswordReset.InvalidOrExpired);
    }

    public async Task<Result> ResetPasswordAsync(
        ResetPasswordRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Token))
            return Result.Failure(ServiceErrors.PasswordReset.InvalidOrExpired);

        var passwordError = PasswordHelper.Validate(request.NewPassword);
        if (passwordError != Error.None)
            return Result.Failure(passwordError);

        var tokenHash = _emailVerificationTokenHasher.Hash(request.Token);
        var validatedUserId = await _redisService.GetPasswordResetTokenUserIdAsync(
            tokenHash,
            cancellationToken);

        if (validatedUserId is null)
            return Result.Failure(ServiceErrors.PasswordReset.InvalidOrExpired);

        var consumedUserId = await _redisService.ConsumePasswordResetTokenAsync(
            tokenHash,
            cancellationToken);

        if (consumedUserId is null)
            return Result.Failure(ServiceErrors.PasswordReset.InvalidOrExpired);

        var user = await _userRepo.GetByIdAsync(
            Id.FromDatabase(consumedUserId.Value),
            cancellationToken);

        if (user is null || !user.IsActive)
            return Result.Failure(ServiceErrors.PasswordReset.InvalidOrExpired);

        var newPasswordHash = _passwordHasher.Hash(request.NewPassword);
        var updateResult = user.Update(user.Username, newPasswordHash, user.IsActive);
        if (updateResult.IsFailure)
            return updateResult;

        IDbContextTransaction? transaction = null;
        try
        {
            transaction = await _unitOfWork.BeginTransactionAsync(cancellationToken);

            var activeTokens = await _refreshTokenRepo
                .GetAllNotRevokedTokensBelongToUserId(user.Id, cancellationToken);

            foreach (var refreshToken in activeTokens)
            {
                refreshToken.Revoke();
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(transaction, cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            if (transaction is not null)
                await _unitOfWork.RollbackTransactionAsync(transaction, CancellationToken.None);

            _logger.LogWarning(
                "Concurrency conflict while resetting password for user {UserId}.",
                user.Id.Value);
            return Result.Failure(ServiceErrors.AuthService.ConcurrencyConflict);
        }
        catch
        {
            if (transaction is not null)
                await _unitOfWork.RollbackTransactionAsync(transaction, CancellationToken.None);

            throw;
        }

        return Result.Success();
    }

    private static string FormatRegistrationId(Guid registrationId) =>
        registrationId.ToString("N", CultureInfo.InvariantCulture);

    public async Task<Result<AuthResultDto>> LoginAsync(
        LoginRequestDto request,
        CancellationToken cancellationToken = default)
    {
        User? user = null;

        var emailResult = Email.Create(request.Identifier);

        if (emailResult.IsSuccess)
        {
            user = await _userRepo.GetByEmailAsync(
                emailResult.Value,
                cancellationToken,
                u => u.Person,
                u => u.Role);
        }
        else
        {
            var usernameResult = Username.Create(request.Identifier);
            if (usernameResult.IsFailure)
                return Result.Failure<AuthResultDto>(ServiceErrors.AuthService.InvalidCredentials);

            user = await _userRepo.GetByUsernameAsync(
                usernameResult.Value,
                cancellationToken,
                u => u.Person,
                u => u.Role);
        }

        if (user == null) return Result.Failure<AuthResultDto>(ServiceErrors.AuthService.InvalidCredentials);

        if (!_passwordHasher.Verify(request.Password, user.PasswordHash))
            return Result.Failure<AuthResultDto>(ServiceErrors.AuthService.InvalidCredentials);

        if (!user.IsActive) return Result.Failure<AuthResultDto>(ServiceErrors.AuthService.UserNotActive);

        if (user.Person?.Email is not null && !user.Person.EmailVerified)
            return Result.Failure<AuthResultDto>(ServiceErrors.AuthService.EmailNotVerified);

        // If we reach here, the credentials are valid

        var generatedAccessToken = _tokenService.CreateAccessToken(user);
        var generatedRefreshToken = _tokenService.CreateRefreshToken();

        var createRefreshTokenResult = RefreshToken.Create(
            user.Id,
            _refreshTokenHasher.Hash(generatedRefreshToken.Value),
            generatedRefreshToken.ExpiresAtUtc,
            request.RememberMe
        );

        if (createRefreshTokenResult.IsFailure)
        {
            _logger.LogError("An error occurred while creating a refresh token.");
            return Result.Failure<AuthResultDto>(createRefreshTokenResult.Error);
        }

        _refreshTokenRepo.Add(createRefreshTokenResult.Value);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(new AuthResultDto(
            new AuthResponseDto(
                user.Id.Value,
                user.Username.Value,
                user.Person?.Email?.Value,
                generatedAccessToken.Value,
                generatedAccessToken.ExpiresAtUtc),
            generatedRefreshToken.Value,
            generatedRefreshToken.ExpiresAtUtc,
            request.RememberMe));
    }

    public async Task<Result<GoogleAuthResultDto>> LoginWithGoogleAsync(
        GoogleLoginRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var redirectUri = string.IsNullOrWhiteSpace(request.RedirectUri)
            ? "postmessage"
            : request.RedirectUri.Trim();

        var googleResult = await _googleOAuthClient.ExchangeAuthorizationCodeAsync(
            request.Code,
            redirectUri,
            cancellationToken);

        if (googleResult.IsFailure)
            return Result.Failure<GoogleAuthResultDto>(googleResult.Error);

        var emailResult = Email.Create(googleResult.Value.Email);
        if (emailResult.IsFailure)
            return Result.Failure<GoogleAuthResultDto>(emailResult.Error);

        var email = emailResult.Value;
        var user = await _userRepo.GetByEmailAsync(
            email,
            cancellationToken,
            u => u.Person,
            u => u.Role);

        if (user is not null)
        {
            if (!user.IsActive)
                return Result.Failure<GoogleAuthResultDto>(ServiceErrors.AuthService.UserNotActive);

            if (user.Person is not null && !user.Person.EmailVerified)
            {
                var verifyResult = user.Person.VerifyEmail(DateTimeOffset.UtcNow);
                if (verifyResult.IsFailure)
                    return Result.Failure<GoogleAuthResultDto>(verifyResult.Error);
            }

            var generatedAccessToken = _tokenService.CreateAccessToken(user);
            var generatedRefreshToken = _tokenService.CreateRefreshToken();

            var createRefreshTokenResult = RefreshToken.Create(
                user.Id,
                _refreshTokenHasher.Hash(generatedRefreshToken.Value),
                generatedRefreshToken.ExpiresAtUtc,
                request.RememberMe);

            if (createRefreshTokenResult.IsFailure)
            {
                _logger.LogError("An error occurred while creating a refresh token for Google login.");
                return Result.Failure<GoogleAuthResultDto>(createRefreshTokenResult.Error);
            }

            _refreshTokenRepo.Add(createRefreshTokenResult.Value);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var authResponse = new AuthResponseDto(
                user.Id.Value,
                user.Username.Value,
                user.Person?.Email?.Value,
                generatedAccessToken.Value,
                generatedAccessToken.ExpiresAtUtc);

            return Result.Success(new GoogleAuthResultDto(
                new GoogleAuthResponseDto(
                    GoogleAuthResponseDto.AuthenticatedStatus,
                    authResponse,
                    RegistrationToken: null,
                    Email: null),
                generatedRefreshToken.Value,
                generatedRefreshToken.ExpiresAtUtc,
                request.RememberMe));
        }

        // New user: Google already verified email ownership, so create/update a verified
        // pending registration session and send the user directly to /register/complete.
        var emailHash = HashEmail(email.Value);
        var existingPending = await _pendingRegistrationStore.GetByEmailHashAsync(
            emailHash,
            cancellationToken);

        var registrationId = existingPending?.RegistrationId ?? Guid.NewGuid();
        var lockId = Guid.NewGuid().ToString("N", CultureInfo.InvariantCulture);
        var (_, rawRegistrationToken) = CreateRegistrationToken(registrationId);
        var registrationTokenHash = _emailVerificationTokenHasher.Hash(rawRegistrationToken);
        var expiresAtUtc = DateTimeOffset.UtcNow + RegistrationSessionLifetime;

        var pendingData = new PendingRegistrationData(
            registrationId,
            email.Value,
            emailHash,
            VerificationTokenHash: string.Empty,
            RegistrationTokenHash: registrationTokenHash,
            RegistrationTokenExpiresAtUtc: expiresAtUtc);

        if (existingPending is not null)
        {
            if (!await _pendingRegistrationStore.TryAcquireLockAsync(
                    registrationId,
                    lockId,
                    Person.Constants.EmailVerificationTokenLifetime,
                    cancellationToken))
            {
                return Result.Failure<GoogleAuthResultDto>(ServiceErrors.GoogleAuth.InvalidCode);
            }

            try
            {
                var updated = await _pendingRegistrationStore.UpdateAsync(
                    pendingData,
                    lockId,
                    Person.Constants.EmailVerificationTokenLifetime,
                    cancellationToken);

                if (!updated)
                    return Result.Failure<GoogleAuthResultDto>(ServiceErrors.GoogleAuth.InvalidCode);
            }
            finally
            {
                await ReleasePendingRegistrationLockAsync(registrationId, lockId);
            }
        }
        else
        {
            var createResult = await _pendingRegistrationStore.TryCreateAsync(
                pendingData,
                lockId,
                Person.Constants.EmailVerificationTokenLifetime,
                cancellationToken);

            try
            {
                if (createResult != PendingRegistrationCreationResult.Created)
                    return Result.Failure<GoogleAuthResultDto>(ServiceErrors.GoogleAuth.InvalidCode);
            }
            finally
            {
                await ReleasePendingRegistrationLockAsync(registrationId, lockId);
            }
        }

        return Result.Success(new GoogleAuthResultDto(
            new GoogleAuthResponseDto(
                GoogleAuthResponseDto.RegistrationRequiredStatus,
                Auth: null,
                RegistrationToken: rawRegistrationToken,
                Email: email.Value)));
    }

    public async Task<Result<AuthResultDto>> RefreshAsync(
        string refreshToken,
        CancellationToken cancellationToken = default)
    {
        var token = await _refreshTokenRepo.GetByTokenHashAsync(
            _refreshTokenHasher.Hash(refreshToken),
            cancellationToken
        );

        if (token == null) return Result.Failure<AuthResultDto>(ServiceErrors.AuthService.InvalidRefreshToken);

        if (token.IsRevoked)
        {
            /* If the token is invalid, revoked, or expired,
            we revoke all tokens for the user to prevent further misuse. */

            _logger.LogWarning("An invalid refresh token was used for user: {UserId}", token.UserId);
            _logger.LogInformation("Revoking all tokens for user: {UserId}", token.UserId);

            var nonRevokedTokens =
                await _refreshTokenRepo.GetAllNotRevokedTokensBelongToUserId(
                    token.UserId,
                    CancellationToken.None);
            foreach (var nonRevokedToken in nonRevokedTokens) nonRevokedToken.Revoke();

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Failure<AuthResultDto>(ServiceErrors.AuthService.InvalidRefreshToken);
        }

        if (token.ExpiresAt <= DateTimeOffset.UtcNow)
            return Result.Failure<AuthResultDto>(
                ServiceErrors.AuthService.InvalidRefreshToken);

        var user = await _userRepo.GetByIdAsync(
            token.UserId,
            cancellationToken,
            u => u.Person,
            u => u.Role,
            u => u.RefreshTokens);

        if (user == null)
        {
            _logger.LogError(
                "User not found for refresh token belonging to user: {UserId}",
                token.UserId);
            return Result.Failure<AuthResultDto>(ServiceErrors.AuthService.UserNotFound);
        }

        if (!user.IsActive)
        {
            _logger.LogWarning("User is not active: {UserId}", token.UserId);
            return Result.Failure<AuthResultDto>(ServiceErrors.AuthService.UserNotActive);
        }

        if (user.Person?.Email is not null && !user.Person.EmailVerified)
        {
            token.Revoke();
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Failure<AuthResultDto>(ServiceErrors.AuthService.EmailNotVerified);
        }

        var generatedAccessToken = _tokenService.CreateAccessToken(user);
        var generatedRefreshToken = _tokenService.CreateRefreshToken();

        var newRefreshTokenHash =
            _refreshTokenHasher.Hash(generatedRefreshToken.Value);

        var createRefreshTokenResult = RefreshToken.Create(
            user.Id,
            newRefreshTokenHash,
            generatedRefreshToken.ExpiresAtUtc,
            token.RememberMe
        );

        if (createRefreshTokenResult.IsFailure)
        {
            _logger.LogError("An error occurred while creating a refresh token.");

            return Result.Failure<AuthResultDto>(
                createRefreshTokenResult.Error);
        }

        // Rotate the old refresh token.
        token.Revoke(newRefreshTokenHash);

        _refreshTokenRepo.Add(createRefreshTokenResult.Value);

        try
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            _logger.LogWarning(
                ex,
                "Refresh token rotation failed due to a concurrency conflict for user: {UserId}",
                user.Id);

            return Result.Failure<AuthResultDto>(
                ServiceErrors.AuthService.ConcurrencyConflict);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(
                ex,
                "Database error occurred while refreshing token for user: {UserId}",
                user.Id);

            return Result.Failure<AuthResultDto>(
                ServiceErrors.Common.Unexpected);
        }

        return Result.Success(new AuthResultDto(
            new AuthResponseDto(
                user.Id.Value,
                user.Username.Value,
                user.Person?.Email?.Value,
                generatedAccessToken.Value,
                generatedAccessToken.ExpiresAtUtc),
            generatedRefreshToken.Value,
            generatedRefreshToken.ExpiresAtUtc,
            token.RememberMe));
    }

    public async Task LogoutAsync(
        string refreshToken,
        CancellationToken cancellationToken = default)
    {
        var token = await _refreshTokenRepo.GetByTokenHashAsync(
            _refreshTokenHasher.Hash(refreshToken),
            cancellationToken
        );

        if (token == null)
        {
            _logger.LogWarning("Attempted to logout with an invalid refresh token.");
            return;
        }

        if (token.IsRevoked)
        {
            _logger.LogWarning(
                "Attempted to logout with a revoked refresh token for user: {UserId}",
                token.UserId);
            return;
        }

        token.Revoke();

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}