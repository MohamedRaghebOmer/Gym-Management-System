namespace GYM.Application.Abstractions.Hashing;

public interface IRefreshTokenHasher
{
    string Hash(string password);
    bool Verify(string password, string hash);
}