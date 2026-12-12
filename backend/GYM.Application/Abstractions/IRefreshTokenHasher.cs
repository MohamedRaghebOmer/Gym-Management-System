namespace GYM.Application.Abstractions;

public interface IRefreshTokenHasher
{
    string Hash(string password);
    bool Verify(string password, string hash);
}