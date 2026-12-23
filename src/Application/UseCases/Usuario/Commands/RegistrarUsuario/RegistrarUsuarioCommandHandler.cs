using Application.Abstractions.Clients;
using Application.Abstractions.Gateways;
using Application.Abstractions.Services;
using Application.Logging;
using Application.UseCases.Usuario.Responses;
using Domain.Exceptions;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Usuario.Commands.RegistrarUsuario;

public sealed class RegistrarUsuarioCommandHandler(
    IUsuarioGateway usuarioGateway,
    IPasswordHasher passwordHasher,
    IJwtIssuer jwtIssuer,
    IAssinaturaClient assinaturaClient,
    ILogger<RegistrarUsuarioCommandHandler> logger) : IRequestHandler<RegistrarUsuarioCommand, TokenResponse>
{
    public async Task<TokenResponse> Handle(
        RegistrarUsuarioCommand request,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Email);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Senha);

        var email = Domain.Entities.Usuario.NormalizeEmail(request.Email);
        Domain.Entities.Usuario.EnsureEmailFormat(email);

        if (await usuarioGateway.ExistsByEmailAsync(email, cancellationToken))
        {
            throw new BusinessRuleException("E-mail já cadastrado.");
        }

        var senhaHash = passwordHasher.HashPassword(request.Senha);
        var usuario = Domain.Entities.Usuario.Criar(email, senhaHash);
        await usuarioGateway.AddAsync(usuario, cancellationToken);

        try
        {
            await assinaturaClient.CriarNoMinimoAsync(usuario.Id, cancellationToken);
        }
        catch (Exception)
        {
            try
            {
                await usuarioGateway.DeleteAsync(usuario.Id, CancellationToken.None);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Falha ao remover usuário após erro na assinatura");
            }

            throw new AssinaturaUnavailableException("Assinatura indisponível.");
        }

        using (DomainLogScope.Begin(logger, ObservabilityEventNames.UsuarioRegistrado, userId: usuario.Id))
        {
            logger.LogInformation("Usuário registrado");
        }

        return new TokenResponse { Token = jwtIssuer.IssueUsuarioToken(usuario.Id, usuario.Role) };
    }
}
