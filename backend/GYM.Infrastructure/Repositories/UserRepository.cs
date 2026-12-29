using System.Linq.Expressions;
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
        return _dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.PersonId == personId, cancellationToken);
    }

    public Task<User?> GetByUsernameAsync(
        Username username,
        CancellationToken cancellationToken = default,
        params Expression<Func<User, object>>[] includes)
    {
        var query = _dbContext.Users
            .AsNoTracking()
            .AsQueryable();

        foreach (var include in includes) query = query.Include(include);

        return query.FirstOrDefaultAsync(
            u => u.Username == username,
            cancellationToken);
    }

    public Task<bool> ExistsByPersonIdAsync(
        Id personId,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.Users
            .AnyAsync(u => u.PersonId == personId, cancellationToken);
    }

    public Task<bool> ExistsByUsernameAsync(
        Username username,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.Users
            .AnyAsync(u => u.Username == username, cancellationToken);
    }

    public Task<User?> GetByEmailAsync(
        Email email,
        CancellationToken cancellationToken = default,
        params Expression<Func<User, object>>[] includes)
    {
        var query = _dbContext.Users
            .AsNoTracking()
            .AsQueryable();

        foreach (var include in includes) query = query.Include(include);

        return query.FirstOrDefaultAsync(
            u => u.Person.Email == email,
            cancellationToken);
    }

    public Task<User?> GetByEmailForVerificationAsync(
        Email email,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.Users
            .AsTracking()
            .Include(user => user.Person)
            .FirstOrDefaultAsync(
                user => user.Person.Email == email,
                cancellationToken);
    }

    public Task<bool> UsernameExists(
        Username username,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.Users
            .AnyAsync(
                u => u.Username == username,
                cancellationToken);
    }
}