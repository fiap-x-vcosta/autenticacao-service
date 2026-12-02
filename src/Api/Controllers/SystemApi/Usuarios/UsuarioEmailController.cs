using Api.Presenters;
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
public sealed class UsuarioEmailController(IMediator mediator, EmailPresenter presenter) : ControllerBase
{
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
