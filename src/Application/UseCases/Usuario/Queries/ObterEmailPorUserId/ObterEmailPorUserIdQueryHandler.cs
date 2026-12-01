using Application.Abstractions.Gateways;
using MediatR;

namespace Application.UseCases.Usuario.Queries.ObterEmailPorUserId;

public sealed class ObterEmailPorUserIdQueryHandler(IUsuarioGateway usuarioGateway)
    : IRequestHandler<ObterEmailPorUserIdQuery, string?>
{
    public async Task<string?> Handle(
        ObterEmailPorUserIdQuery request,
        CancellationToken cancellationToken)
    {
        var usuario = await usuarioGateway.GetByIdAsync(request.UserId, cancellationToken);
        return usuario?.Email;
    }
}
