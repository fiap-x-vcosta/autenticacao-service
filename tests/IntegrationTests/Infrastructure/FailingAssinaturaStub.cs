using Application.Abstractions.Clients;
using Domain.Exceptions;

namespace IntegrationTests.Infrastructure;

internal sealed class FailingAssinaturaStub : IAssinaturaClient
{
    public Task CriarNoMinimoAsync(Guid userId, CancellationToken cancellationToken) =>
        throw new AssinaturaUnavailableException("Assinatura indisponível.");
}
