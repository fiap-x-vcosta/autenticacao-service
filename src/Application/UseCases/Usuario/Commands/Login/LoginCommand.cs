using Application.UseCases.Usuario.Responses;
using MediatR;

namespace Application.UseCases.Usuario.Commands.Login;

public sealed class LoginCommand : IRequest<TokenResponse>
{
    public required string Email { get; init; }

    public required string Senha { get; init; }
}
