using GYM.Domain.Abstractions;
using GYM.Domain.Entities;
using GYM.Domain.ValueObjects;

namespace GYM.Domain.Repositories;

public interface IPersonRepository : IRepository<Person>
{
    public Task<bool> EmailExists(
        Email personEmail,
        CancellationToken cancellationToken = default);
}