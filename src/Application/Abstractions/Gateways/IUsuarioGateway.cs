using Domain.Entities;

namespace Application.Abstractions.Gateways;

public interface IUsuarioGateway
{
    Task<Usuario?> GetByEmailAsync(string email, CancellationToken cancellationToken);

    Task<Usuario?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken);

    Task AddAsync(Usuario usuario, CancellationToken cancellationToken);

    Task UpdateAsync(Usuario usuario, CancellationToken cancellationToken);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken);

    Task<UsuarioListPage> ListAsync(
        int limit,
        string? cursor,
        string? emailContem,
        CancellationToken cancellationToken);
}
