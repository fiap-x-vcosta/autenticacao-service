using Application.Abstractions.Gateways;
using Application.Abstractions.Services;
using Application.UseCases.Usuario.Responses;
using MediatR;

namespace Application.UseCases.Usuario.Commands.Login;

public sealed class LoginCommandHandler(
    IUsuarioGateway usuarioGateway,
    IPasswordHasher passwordHasher,
    IJwtIssuer jwtIssuer) : IRequestHandler<LoginCommand, TokenResponse>
{
    public async Task<TokenResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Email);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Senha);

        var email = Domain.Entities.Usuario.NormalizeEmail(request.Email);
        var usuario = await usuarioGateway.GetByEmailAsync(email, cancellationToken);

        if (usuario is null ||
            !passwordHasher.VerifyPassword(usuario.SenhaHash, request.Senha))
        {
            throw new UnauthorizedAccessException("E-mail ou senha inválidos.");
        }

        return new TokenResponse { Token = jwtIssuer.IssueUsuarioToken(usuario.Id) };
    }
}
