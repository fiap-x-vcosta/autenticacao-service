namespace Application.UseCases.Usuario.Queries.ListarUsuarios;

public sealed record ListarUsuariosResult(
    IReadOnlyList<UsuarioListItem> Items,
    string? NextCursor,
    string? PrevCursor,
    int TotalCount,
    int TotalPages,
    int Limit);

public sealed record UsuarioListItem(
    Guid UserId,
    string Email,
    string Role,
    DateTime CriadoEm);
