namespace Infrastructure.Services;

public sealed class JwtIssuerOptions
{
    public const string SectionName = "Jwt";

    public string SigningKeyPem { get; set; } = string.Empty;

    public string KeyId { get; set; } = "autenticacao-2026";

    public string Issuer { get; set; } = "autenticacao-service";

    public string Audience { get; set; } = "fiap-x";

    public int LifetimeMinutes { get; set; } = 60;
}
