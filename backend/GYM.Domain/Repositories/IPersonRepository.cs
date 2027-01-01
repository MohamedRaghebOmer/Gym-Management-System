using GYM.Domain.Abstractions;
using GYM.Domain.Entities;
using GYM.Domain.ValueObjects;

namespace GYM.Domain.Repositories;

public interface IPersonRepository : IRepository<Person>
{
    Task<bool?> GetEmailVerificationStatusAsync(
        Email personEmail,
        CancellationToken cancellationToken = default);
}