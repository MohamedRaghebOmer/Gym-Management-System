namespace GYM.Application.Abstractions.Hashing;

public interface IEmailVerificationTokenHasher
{
    string Hash(string token);
}
