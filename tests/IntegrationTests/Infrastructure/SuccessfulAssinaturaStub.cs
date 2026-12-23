using Application.Abstractions.Clients;

namespace IntegrationTests.Infrastructure;

internal sealed class SuccessfulAssinaturaStub : IAssinaturaClient
{
    public Task CriarNoMinimoAsync(Guid userId, CancellationToken cancellationToken) =>
        Task.CompletedTask;
}
