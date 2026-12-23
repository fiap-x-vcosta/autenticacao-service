using Application.Abstractions.Gateways;
using Application.Abstractions.Services;
using Domain.Entities;
using Microsoft.Extensions.Options;

namespace Infrastructure.Services;

public sealed class AdminSeeder(
    IUsuarioGateway usuarioGateway,
    IPasswordHasher passwordHasher,
    IOptions<SeedAdminOptions> options) : IAdminSeeder
{
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var senha = options.Value.Senha;
        if (string.IsNullOrWhiteSpace(senha))
        {
            return;
        }

        var email = string.IsNullOrWhiteSpace(options.Value.Email)
            ? SeedAdminOptions.DefaultEmail
            : options.Value.Email;

        var normalized = Usuario.NormalizeEmail(email);
        Usuario.EnsureEmailFormat(normalized);

        var existing = await usuarioGateway.GetByEmailAsync(normalized, cancellationToken);
        if (existing is null)
        {
            var admin = Usuario.CriarAdmin(normalized, passwordHasher.HashPassword(senha));
            await usuarioGateway.AddAsync(admin, cancellationToken);
            return;
        }

        if (existing.Role == UsuarioRoles.Admin)
        {
            return;
        }

        existing.PromoverParaAdmin();
        await usuarioGateway.UpdateAsync(existing, cancellationToken);
    }
}
