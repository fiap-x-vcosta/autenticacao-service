using Domain.Entities;

namespace Application.Abstractions.Gateways;

public sealed record UsuarioListPage(
    IReadOnlyList<Usuario> Items,
    string? NextCursor,
    string? PrevCursor,
    int TotalCount);
