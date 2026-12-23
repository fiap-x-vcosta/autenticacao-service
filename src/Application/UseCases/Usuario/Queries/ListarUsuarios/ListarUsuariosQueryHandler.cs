using Application.Abstractions.Gateways;
using MediatR;

namespace Application.UseCases.Usuario.Queries.ListarUsuarios;

public sealed class ListarUsuariosQueryHandler(IUsuarioGateway usuarioGateway)
    : IRequestHandler<ListarUsuariosQuery, ListarUsuariosResult>
{
    public const int DefaultLimit = 20;
    public const int MaxLimit = 50;
    public const int MaxEmailFilterLength = 320;

    public async Task<ListarUsuariosResult> Handle(
        ListarUsuariosQuery request,
        CancellationToken cancellationToken)
    {
        if (request.Limit is < 1 or > MaxLimit)
        {
            throw new ArgumentException("limit inválido.", nameof(request));
        }

        var emailContem = NormalizeEmailFilter(request.Email);
        var page = await usuarioGateway.ListAsync(
            request.Limit,
            request.Cursor,
            emailContem,
            cancellationToken);

        var items = page.Items
            .Select(u => new UsuarioListItem(u.Id, u.Email, u.Role, u.CriadoEm))
            .ToArray();

        var totalPages = page.TotalCount == 0
            ? 0
            : (int)Math.Ceiling(page.TotalCount / (double)request.Limit);

        return new ListarUsuariosResult(
            items,
            page.NextCursor,
            page.PrevCursor,
            page.TotalCount,
            totalPages,
            request.Limit);
    }

    private static string? NormalizeEmailFilter(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return null;
        }

        var trimmed = email.Trim();
        if (trimmed.Length > MaxEmailFilterLength)
        {
            throw new ArgumentException("email inválido.", nameof(email));
        }

        var normalized = trimmed.ToLowerInvariant();
        return normalized.Length == 0 ? null : normalized;
    }
}
