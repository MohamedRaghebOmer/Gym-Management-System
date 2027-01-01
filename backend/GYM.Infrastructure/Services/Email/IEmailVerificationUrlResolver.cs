namespace GYM.Infrastructure.Services.Email;

public interface IEmailVerificationUrlResolver
{
    string ResolveVerificationUrl(string configuredUrl);

    string ResolveResetPasswordUrl(string configuredUrl);
}
