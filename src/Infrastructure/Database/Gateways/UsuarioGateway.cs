using Application.Abstractions.Gateways;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Database.Gateways;

public sealed class UsuarioGateway(AppDbContext dbContext) : IUsuarioGateway
{
    public Task<Usuario?> GetByEmailAsync(string email, CancellationToken cancellationToken)
    {
        var normalized = Usuario.NormalizeEmail(email);
        return dbContext.Usuarios.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == normalized, cancellationToken);
    }

    public Task<Usuario?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.Usuarios.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

    public Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken)
    {
        var normalized = Usuario.NormalizeEmail(email);
        return dbContext.Usuarios.AsNoTracking()
            .AnyAsync(u => u.Email == normalized, cancellationToken);
    }

    public async Task AddAsync(Usuario usuario, CancellationToken cancellationToken)
    {
        dbContext.Usuarios.Add(usuario);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
