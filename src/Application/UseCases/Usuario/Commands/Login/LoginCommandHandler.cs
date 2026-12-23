using Application.Abstractions.Gateways;
using Application.Abstractions.Services;
using Application.Logging;
using Application.UseCases.Usuario.Responses;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Usuario.Commands.Login;

public sealed class LoginCommandHandler(
    IUsuarioGateway usuarioGateway,
    IPasswordHasher passwordHasher,
    IJwtIssuer jwtIssuer,
    ILogger<LoginCommandHandler> logger) : IRequestHandler<LoginCommand, TokenResponse>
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
            using (DomainLogScope.Begin(logger, ObservabilityEventNames.UsuarioLoginFalha))
            {
                logger.LogWarning("Login falhou");
            }

            throw new UnauthorizedAccessException("E-mail ou senha inválidos.");
        }

        using (DomainLogScope.Begin(logger, ObservabilityEventNames.UsuarioLoginSucesso, userId: usuario.Id))
        {
            logger.LogInformation("Login bem-sucedido");
        }

        return new TokenResponse { Token = jwtIssuer.IssueUsuarioToken(usuario.Id, usuario.Role) };
    }
}
