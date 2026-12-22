using GYM.Domain.Entities;
using GYM.Domain.Repositories;
using GYM.Domain.ValueObjects;
using GYM.Infrastructure.Abstractions;
using GYM.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GYM.Infrastructure.Repositories;

internal sealed class PersonRepository : Repository<Person>, IPersonRepository
{
    private readonly GymDbContext _dbContext;

    public PersonRepository(GymDbContext dbContext)
        : base(dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<bool> EmailExists(
        Email personEmail,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.People.AnyAsync(
            p => p.Email == personEmail,
            cancellationToken);
    }
}