namespace Application.Abstractions.Clients;

public interface IAssinaturaClient
{
    Task CriarNoMinimoAsync(Guid userId, CancellationToken cancellationToken);
}
