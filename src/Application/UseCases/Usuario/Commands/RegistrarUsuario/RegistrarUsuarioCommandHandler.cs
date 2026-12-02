using Application.Abstractions.Gateways;
using Application.Abstractions.Services;
using Application.UseCases.Usuario.Responses;
using Domain.Exceptions;
using MediatR;

namespace Application.UseCases.Usuario.Commands.RegistrarUsuario;

public sealed class RegistrarUsuarioCommandHandler(
    IUsuarioGateway usuarioGateway,
    IPasswordHasher passwordHasher,
    IJwtIssuer jwtIssuer) : IRequestHandler<RegistrarUsuarioCommand, TokenResponse>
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

        return new TokenResponse { Token = jwtIssuer.IssueUsuarioToken(usuario.Id) };
    }
}
