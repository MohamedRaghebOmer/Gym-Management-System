using GYM.Application.DTOs.Authentication;
using GYM.Application.Errors;
using GYM.Application.ServicesInterfaces;
using GYM.Domain.Abstractions;
using GYM.Domain.Entities;
using GYM.Domain.Repositories;
using GYM.Domain.Shared;
using GYM.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using GYM.Application.Helpers;
using GYM.Application.Abstractions.Hashing;


namespace GYM.Application.Services;

public sealed class AuthService : IAuthService
{
    private readonly IGymRepository _gymRepo;
    private readonly ILogger<AuthService> _logger;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IPersonRepository _personRepo;
    private readonly IRefreshTokenHasher _refreshTokenHasher;
    private readonly IRefreshTokenRepository _refreshTokenRepo;
    private readonly ITokenService _tokenService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserRepository _userRepo;

    public AuthService(
        IGymRepository gymRepo,
        IPersonRepository personRepo,
        IUserRepository userRepo,
        IPasswordHasher passwordHasher,
        IRefreshTokenHasher refreshTokenHasher,
        ITokenService tokenService,
        IRefreshTokenRepository refreshTokenRepo,
        ILogger<AuthService> logger,
        IUnitOfWork unitOfWork)
    {
        _gymRepo = gymRepo;
        _personRepo = personRepo;
        _userRepo = userRepo;
        _passwordHasher = passwordHasher;
        _refreshTokenHasher = refreshTokenHasher;
        _tokenService = tokenService;
        _refreshTokenRepo = refreshTokenRepo;
        _logger = logger;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<AuthResultDto>> RegisterAsync(
        RegisterRequestDto request,
        CancellationToken cancellationToken = default)
    {
        List<Error> errors = [];

        var phoneResult = Phone.Create(request.Person.Phone);
        if (phoneResult.IsFailure) errors.Add(phoneResult.Error);

        Result<Email>? emailResult = null;
        if (!string.IsNullOrWhiteSpace(request.Person.Email))
        {
            emailResult = Email.Create(request.Person.Email);
            if (emailResult.IsFailure) errors.Add(emailResult.Error);
        }

        if (emailResult?.IsSuccess == true)
        {
            var emailExists =
                await _personRepo.EmailExists(
                    emailResult.Value,
                    cancellationToken);

            if (emailExists) errors.Add(ServiceErrors.AuthService.EmailAlreadyExists);
        }

        var dateOfBirthResult = DateOfBirth.Create(request.Person.DateOfBirth);
        if (dateOfBirthResult.IsFailure) errors.Add(dateOfBirthResult.Error);

        var usernameResult = Username.Create(request.User.Username);
        if (usernameResult.IsFailure)
        {
            errors.Add(usernameResult.Error);
        }
        else
        {
            var usernameExists =
                await _userRepo.UsernameExists(
                    usernameResult.Value,
                    cancellationToken);

            if (usernameExists) errors.Add(ServiceErrors.AuthService.UsernameAlreadyExists);
        }

        // Validate password
        var passwordValidationError = PasswordHelper.Validate(request.User.Password);
        if (passwordValidationError != Error.None)
            errors.Add(passwordValidationError);

        if (errors.Count > 0)
            return Result.Failure<AuthResultDto>(new ValidationErrors(errors.ToArray()));

        var createGymResult = Gym.Create(null);
        if (createGymResult.IsFailure)
        {
            errors.Add(createGymResult.Error);
            return Result.Failure<AuthResultDto>(new ValidationErrors(errors.ToArray()));
        }

        var transaction =
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            _gymRepo.Add(createGymResult.Value);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var createPersonResult = Person.Create(
                createGymResult.Value.Id,
                request.Person.FullName,
                phoneResult.Value,
                emailResult?.Value,
                dateOfBirthResult.Value,
                request.Person.Gender,
                request.Person.Address);

            if (createPersonResult.IsFailure)
            {
                await _unitOfWork.RollbackTransactionAsync(transaction, cancellationToken);
                return Result.Failure<AuthResultDto>(createPersonResult.Error);
            }

            _personRepo.Add(createPersonResult.Value);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var createUserResult = User.Create(
                createPersonResult.Value.Id,
                usernameResult.Value,
                _passwordHasher.Hash(request.User.Password),
                Role.Constants.AdminRoleId
            );

            if (createUserResult.IsFailure)
            {
                await _unitOfWork.RollbackTransactionAsync(transaction, cancellationToken);
                return Result.Failure<AuthResultDto>(createUserResult.Error);
            }

            _userRepo.Add(createUserResult.Value);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var user =
                await _userRepo.GetByIdAsync(
                    createUserResult.Value.Id,
                    cancellationToken,
                    u => u.Person,
                    u => u.Role,
                    u => u.RefreshTokens);

            if (user == null)
            {
                await _unitOfWork.RollbackTransactionAsync(transaction, cancellationToken);
                return Result.Failure<AuthResultDto>(ServiceErrors.AuthService.UserNotFound);
            }

            var generatedAccessToken =
                _tokenService.CreateAccessToken(user);

            var generatedRefreshToken =
                _tokenService.CreateRefreshToken();

            var createRefreshTokenResult = RefreshToken.Create(
                createUserResult.Value.Id,
                _refreshTokenHasher.Hash(generatedRefreshToken.Value),
                generatedRefreshToken.ExpiresAtUtc,
                true
            );

            if (createRefreshTokenResult.IsFailure)
            {
                _logger.LogError("An error occurred while creating a refresh token.");
                await _unitOfWork.RollbackTransactionAsync(transaction, cancellationToken);
                return Result.Failure<AuthResultDto>(createRefreshTokenResult.Error);
            }

            _refreshTokenRepo.Add(createRefreshTokenResult.Value);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            await _unitOfWork.CommitTransactionAsync(transaction, cancellationToken);
            return Result.Success(new AuthResultDto(
                new AuthResponseDto(
                    createUserResult.Value.Id.Value,
                    createUserResult.Value.Username.Value,
                    createPersonResult.Value.Email?.Value,
                    generatedAccessToken.Value,
                    generatedAccessToken.ExpiresAtUtc),
                generatedRefreshToken.Value,
                generatedRefreshToken.ExpiresAtUtc,
                true));
        }
        catch (Exception e)
        {
            await _unitOfWork.RollbackTransactionAsync(transaction, CancellationToken.None);
            _logger.LogError(e, "An error occurred while registering a new user.");
            throw;
        }
    }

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
                user.Person.Email?.Value,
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