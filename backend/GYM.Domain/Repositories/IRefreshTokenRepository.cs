using GYM.Domain.Abstractions;
using GYM.Domain.Entities;
using GYM.Domain.ValueObjects;

namespace GYM.Domain.Repositories;

public interface IRefreshTokenRepository : IRepository<RefreshToken>
{
    Task<RefreshToken?> GetByTokenHashAsync(
        string tokenHash,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByTokenHashAsync(
        string tokenHash,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Gets all non-revoked refresh tokens that belong to a specific user by their user ID.
    /// </summary>
    /// <param name="tokenUserId">The ID of the user whose refresh tokens should be retrieved.</param>
    /// <param name="cancellationToken">The cancellation token to use for the operation.</param>
    /// <returns>A list of non-revoked refresh tokens associated with the given user ID.</returns>
    Task<List<RefreshToken>> GetAllNotRevokedTokensBelongToUserId(
        Id tokenUserId,
        CancellationToken cancellationToken = default);
}