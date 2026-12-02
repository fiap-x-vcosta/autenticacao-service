using Api.Contracts.Validation;
using Api.Presenters;
using Application.UseCases.Usuario.Commands.RegistrarUsuario;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Business.Registro;

[ApiController]
[Route("autenticacao")]
public sealed class RegistroController(
    IMediator mediator,
    TokenPresenter presenter,
    IValidator<RegistroRequest> validator) : ControllerBase
{
    [HttpPost("registro")]
    public async Task<IActionResult> Registrar(
        [FromBody] RegistroRequest request,
        CancellationToken cancellationToken)
    {
        var validationResult = validator.Validate(request);
        if (!validationResult.IsValid)
        {
            return BadRequest(new { errors = validationResult.Errors });
        }

        var response = await mediator.Send(
            new RegistrarUsuarioCommand { Email = request.Email, Senha = request.Senha },
            cancellationToken);

        return Ok(presenter.Present(response));
    }
}
