namespace Domain.Entities;

public sealed class Usuario
{
    public Guid Id { get; private set; }

    public string Email { get; private set; } = string.Empty;

    public string SenhaHash { get; private set; } = string.Empty;

    public string Role { get; private set; } = UsuarioRoles.User;

    public DateTime CriadoEm { get; private set; }

    private Usuario()
    {
    }

    public static Usuario Criar(string email, string senhaHash)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        ArgumentException.ThrowIfNullOrWhiteSpace(senhaHash);

        var normalized = NormalizeEmail(email);
        EnsureEmailFormat(normalized);

        return new Usuario
        {
            Id = Guid.NewGuid(),
            Email = normalized,
            SenhaHash = senhaHash,
            Role = UsuarioRoles.User,
            CriadoEm = DateTime.UtcNow
        };
    }

    public static Usuario CriarAdmin(string email, string senhaHash)
    {
        var usuario = Criar(email, senhaHash);
        usuario.PromoverParaAdmin();
        return usuario;
    }

    public void PromoverParaAdmin()
    {
        Role = UsuarioRoles.Admin;
    }

    public static string NormalizeEmail(string email)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        return email.Trim().ToLowerInvariant();
    }

    public static void EnsureEmailFormat(string email)
    {
        if (string.IsNullOrWhiteSpace(email) ||
            email.Contains(' ', StringComparison.Ordinal) ||
            email.Count(c => c == '@') != 1 ||
            email.StartsWith('@') ||
            email.EndsWith('@'))
        {
            throw new ArgumentException("E-mail inválido.", nameof(email));
        }

        var parts = email.Split('@');
        if (parts[0].Length == 0 || parts[1].Length == 0 || !parts[1].Contains('.', StringComparison.Ordinal))
        {
            throw new ArgumentException("E-mail inválido.", nameof(email));
        }
    }
}
