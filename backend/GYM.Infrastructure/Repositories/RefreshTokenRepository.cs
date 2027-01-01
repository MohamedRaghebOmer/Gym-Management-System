using GYM.Domain.Entities;
using GYM.Domain.Repositories;
using GYM.Domain.ValueObjects;
using GYM.Infrastructure.Abstractions;
using GYM.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GYM.Infrastructure.Repositories;

internal sealed class RefreshTokenRepository : Repository<RefreshToken>, IRefreshTokenRepository
{
    private readonly GymDbContext _dbContext;

    public RefreshTokenRepository(GymDbContext dbContext)
        : base(dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<RefreshToken?> GetByTokenHashAsync(
        string tokenHash,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.Set<RefreshToken>()
            .FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash, cancellationToken);
    }

    public Task<bool> ExistsByTokenHashAsync(
        string tokenHash,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.Set<RefreshToken>()
            .AnyAsync(rt => rt.TokenHash == tokenHash, cancellationToken);
    }

    public Task<List<RefreshToken>> GetAllNotRevokedTokensBelongToUserId(
        Id tokenUserId,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.RefreshTokens
            .Where(t => t.UserId == tokenUserId && !t.IsRevoked)
            .ToListAsync(cancellationToken);
    }
}