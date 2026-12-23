namespace Infrastructure.Services;

public sealed class SeedAdminOptions
{
    public const string SectionName = "SeedAdmin";

    public const string DefaultEmail = "admin@teste.com";

    public string Email { get; set; } = DefaultEmail;

    public string Senha { get; set; } = string.Empty;
}
