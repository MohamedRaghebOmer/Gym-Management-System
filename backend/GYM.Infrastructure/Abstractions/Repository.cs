using System.Linq.Expressions;
using GYM.Domain.Abstractions;
using GYM.Domain.Primitives;
using GYM.Domain.ValueObjects;
using GYM.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GYM.Infrastructure.Abstractions;

public class Repository<TEntity>(GymDbContext _dbContext)
    : IRepository<TEntity>
    where TEntity : Entity
{
    public void Add(TEntity entity)
    {
        _dbContext.Set<TEntity>().Add(entity);
    }

    public Task<bool> ExistsAsync(
        Id id,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.Set<TEntity>()
            .AnyAsync(e => e.Id == id, cancellationToken);
    }

    public async Task<TEntity?> GetByIdAsync(
        Id id,
        CancellationToken cancellationToken = default,
        params Expression<Func<TEntity, object>>[] includes)
    {
        IQueryable<TEntity> query = _dbContext.Set<TEntity>();

        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        return await query.FirstOrDefaultAsync(
            entity => EF.Property<Id>(entity, "Id") == id,
            cancellationToken);
    }

    public async Task<bool> RemoveAsync(
        Id id,
        CancellationToken cancellationToken = default)
    {
        var entity = await GetByIdAsync(id, cancellationToken);

        if (entity is null)
            return false;

        _dbContext.Set<TEntity>()
            .Remove(entity);

        return true;
    }

    public Task<List<TEntity>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return _dbContext.Set<TEntity>()
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }
}