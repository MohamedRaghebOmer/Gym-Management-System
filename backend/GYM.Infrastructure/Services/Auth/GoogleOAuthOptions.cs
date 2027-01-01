namespace GYM.Infrastructure.Services.Auth;

public sealed class GoogleOAuthOptions
{
    public const string SectionName = "Google";
    public const string DefaultTokenEndpoint = "https://oauth2.googleapis.com/token";

    public string ClientId { get; set; } = string.Empty;

    public string ClientSecret { get; set; } = string.Empty;

    public string TokenEndpoint { get; set; } = DefaultTokenEndpoint;

    public int TimeoutSeconds { get; set; } = 15;

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(ClientId) &&
        !string.IsNullOrWhiteSpace(ClientSecret);
}
