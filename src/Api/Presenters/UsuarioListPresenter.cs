using Api.ViewModels;
using Application.UseCases.Usuario.Queries.ListarUsuarios;

namespace Api.Presenters;

public sealed class UsuarioListPresenter
{
    public UsuarioListViewModel Present(ListarUsuariosResult result) =>
        new()
        {
            Items = result.Items.Select(i => new UsuarioListItemViewModel
            {
                UserId = i.UserId,
                Email = i.Email,
                Role = i.Role,
                CriadoEm = i.CriadoEm
            }).ToArray(),
            NextCursor = result.NextCursor,
            PrevCursor = result.PrevCursor,
            TotalCount = result.TotalCount,
            TotalPages = result.TotalPages,
            Limit = result.Limit
        };
}
