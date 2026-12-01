using Application.UseCases.Usuario.Responses;
using MediatR;

namespace Application.UseCases.Usuario.Commands.RegistrarUsuario;

public sealed class RegistrarUsuarioCommand : IRequest<TokenResponse>
{
    public required string Email { get; init; }

    public required string Senha { get; init; }
}
