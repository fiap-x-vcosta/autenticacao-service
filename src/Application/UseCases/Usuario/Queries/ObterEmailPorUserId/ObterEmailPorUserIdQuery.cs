using MediatR;

namespace Application.UseCases.Usuario.Queries.ObterEmailPorUserId;

public sealed class ObterEmailPorUserIdQuery : IRequest<string?>
{
    public required Guid UserId { get; init; }
}
