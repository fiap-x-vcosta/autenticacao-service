namespace Api.ViewModels;

public sealed class UsuarioListItemViewModel
{
    public Guid UserId { get; init; }

    public string Email { get; init; } = string.Empty;

    public string Role { get; init; } = string.Empty;

    public DateTime CriadoEm { get; init; }
}
