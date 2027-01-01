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

    public Task<bool?> GetEmailVerificationStatusAsync(
        Email personEmail,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.People
            .Where(person => person.Email == personEmail)
            .Select(person => (bool?)person.EmailVerified)
            .SingleOrDefaultAsync(
                cancellationToken);
    }
}