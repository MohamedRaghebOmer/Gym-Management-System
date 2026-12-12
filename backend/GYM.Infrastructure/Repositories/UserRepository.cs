using GYM.Domain.Entities;
using GYM.Domain.Repositories;
using GYM.Domain.ValueObjects;
using GYM.Infrastructure.Abstractions;
using GYM.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GYM.Infrastructure.Repositories;

internal sealed class UserRepository : Repository<User>, IUserRepository
{
    private readonly GymDbContext _dbContext;

    public UserRepository(GymDbContext dbContext)
        : base(dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<User?> GetByPersonIdAsync(
        Id personId,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.Set<User>()
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.PersonId == personId, cancellationToken);
    }

    public Task<User?> GetByUsernameAsync(
        Username username,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.Set<User>()
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Username == username, cancellationToken);
    }

    public Task<bool> ExistsByPersonIdAsync(
        Id personId,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.Set<User>()
            .AnyAsync(u => u.PersonId == personId, cancellationToken);
    }

    public Task<bool> ExistsByUsernameAsync(
        Username username,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.Set<User>()
            .AnyAsync(u => u.Username == username, cancellationToken);
    }

    public Task<User?> GetByEmailAsync(
        Email email,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.Users
            .FirstOrDefaultAsync(u => u.Person.Email == email, cancellationToken);
    }
}