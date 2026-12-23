using Application.Abstractions.Clients;
using Application.Abstractions.Gateways;
using Application.Abstractions.Services;
using Domain.Entities;
using Microsoft.Extensions.Options;

namespace Infrastructure.Services;

public sealed class AdminSeeder(
    IUsuarioGateway usuarioGateway,
    IPasswordHasher passwordHasher,
    IAssinaturaClient assinaturaClient,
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
        Usuario admin;
        if (existing is null)
        {
            admin = Usuario.CriarAdmin(normalized, passwordHasher.HashPassword(senha));
            await usuarioGateway.AddAsync(admin, cancellationToken);
        }
        else
        {
            admin = existing;
            if (admin.Role != UsuarioRoles.Admin)
            {
                admin.PromoverParaAdmin();
                await usuarioGateway.UpdateAsync(admin, cancellationToken);
            }
        }

        await assinaturaClient.CriarNoMinimoAsync(admin.Id, cancellationToken);
    }
}
