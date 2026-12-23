using Api.Presenters;
using Application.UseCases.Usuario.Queries.ListarUsuarios;
using Application.UseCases.Usuario.Queries.ObterEmailPorUserId;
using BuildingBlocks.Http.Auth;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.SystemApi.Usuarios;

[ApiController]
[AllowAnonymous]
[ServiceKeyAuthorize]
[Route("system/autenticacao/usuarios")]
public sealed class UsuarioEmailController(
    IMediator mediator,
    EmailPresenter presenter,
    UsuarioListPresenter listPresenter) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] int limit = ListarUsuariosQueryHandler.DefaultLimit,
        [FromQuery] string? cursor = null,
        [FromQuery] string? email = null,
        CancellationToken cancellationToken = default)
    {
        var result = await mediator.Send(
            new ListarUsuariosQuery(limit, cursor, email),
            cancellationToken);

        return Ok(listPresenter.Present(result));
    }

    [HttpGet("{userId:guid}/email")]
    public async Task<IActionResult> GetEmail(Guid userId, CancellationToken cancellationToken)
    {
        var email = await mediator.Send(
            new ObterEmailPorUserIdQuery { UserId = userId },
            cancellationToken);

        if (email is null)
        {
            return NotFound();
        }

        return Ok(presenter.Present(email));
    }
}
