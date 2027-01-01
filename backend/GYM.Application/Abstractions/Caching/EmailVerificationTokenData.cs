namespace GYM.Application.Abstractions.Caching;

public sealed record EmailVerificationTokenData(int PersonId, string EmailHash);
