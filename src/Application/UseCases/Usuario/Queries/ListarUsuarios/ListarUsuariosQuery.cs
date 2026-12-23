using MediatR;

namespace Application.UseCases.Usuario.Queries.ListarUsuarios;

public sealed record ListarUsuariosQuery(
    int Limit,
    string? Cursor,
    string? Email) : IRequest<ListarUsuariosResult>;
