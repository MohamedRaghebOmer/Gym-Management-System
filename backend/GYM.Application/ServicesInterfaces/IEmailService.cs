namespace GYM.Application.ServicesInterfaces;

public interface IEmailService
{
    Task SendVerificationEmailAsync(
        string recipient,
        string token,
        CancellationToken cancellationToken = default);

    Task SendPasswordResetEmailAsync(
        string recipient,
        string token,
        CancellationToken cancellationToken = default);
}
