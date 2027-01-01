using System.Linq.Expressions;
using GYM.Domain.Abstractions;
using GYM.Domain.Entities;
using GYM.Domain.ValueObjects;

namespace GYM.Domain.Repositories;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByPersonIdAsync(
        Id personId,
        CancellationToken cancellationToken = default);

    Task<User?> GetByUsernameAsync(
        Username username,
        CancellationToken cancellationToken = default,
        params Expression<Func<User, object>>[] includes);

    Task<bool> ExistsByPersonIdAsync(
        Id personId,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByUsernameAsync(
        Username username,
        CancellationToken cancellationToken = default);

    Task<User?> GetByEmailAsync(
        Email email,
        CancellationToken cancellationToken = default,
        params Expression<Func<User, object>>[] includes);

    Task<User?> GetByEmailForVerificationAsync(
        Email email,
        CancellationToken cancellationToken = default);

    Task<bool> UsernameExists(
        Username username,
        CancellationToken cancellationToken = default);
}