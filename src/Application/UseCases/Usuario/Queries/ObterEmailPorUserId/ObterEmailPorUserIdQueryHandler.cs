using Application.Abstractions.Gateways;
using Application.Logging;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Usuario.Queries.ObterEmailPorUserId;

public sealed class ObterEmailPorUserIdQueryHandler(
    IUsuarioGateway usuarioGateway,
    ILogger<ObterEmailPorUserIdQueryHandler> logger)
    : IRequestHandler<ObterEmailPorUserIdQuery, string?>
{
    public async Task<string?> Handle(
        ObterEmailPorUserIdQuery request,
        CancellationToken cancellationToken)
    {
        var usuario = await usuarioGateway.GetByIdAsync(request.UserId, cancellationToken);
        if (usuario is null)
        {
            using (DomainLogScope.Begin(
                       logger,
                       ObservabilityEventNames.UsuarioEmailNaoEncontrado,
                       userId: request.UserId))
            {
                logger.LogWarning("E-mail não encontrado para userId");
            }

            return null;
        }

        return usuario.Email;
    }
}
