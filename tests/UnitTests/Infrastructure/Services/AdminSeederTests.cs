using Application.Abstractions.Clients;
using Application.Abstractions.Gateways;
using Application.Abstractions.Services;
using Domain.Entities;
using Domain.Exceptions;
using Infrastructure.Services;
using Microsoft.Extensions.Options;
using Moq;

namespace UnitTests.Infrastructure.Services;

public sealed class AdminSeederTests
{
    [Fact]
    public async Task SeedAsync_SemSenha_NaoPersiste()
    {
        // Arrange
        var gateway = new Mock<IUsuarioGateway>();
        var assinatura = new Mock<IAssinaturaClient>();
        var seeder = CreateSeeder(gateway, assinatura, senha: "");

        // Act
        await seeder.SeedAsync(CancellationToken.None);

        // Assert
        gateway.Verify(g => g.AddAsync(It.IsAny<Usuario>(), It.IsAny<CancellationToken>()), Times.Never);
        gateway.Verify(g => g.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        assinatura.Verify(
            a => a.CriarNoMinimoAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task SeedAsync_QuandoNaoExiste_CriaAdminEAssinatura()
    {
        // Arrange
        var gateway = new Mock<IUsuarioGateway>();
        gateway.Setup(g => g.GetByEmailAsync("admin@teste.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync((Usuario?)null);
        Usuario? saved = null;
        gateway.Setup(g => g.AddAsync(It.IsAny<Usuario>(), It.IsAny<CancellationToken>()))
            .Callback<Usuario, CancellationToken>((u, _) => saved = u)
            .Returns(Task.CompletedTask);

        var hasher = new Mock<IPasswordHasher>();
        hasher.Setup(h => h.HashPassword("senha-admin")).Returns("hash-admin");
        var assinatura = new Mock<IAssinaturaClient>();
        assinatura.Setup(a => a.CriarNoMinimoAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        var seeder = CreateSeeder(gateway, hasher, assinatura, "senha-admin");

        // Act
        await seeder.SeedAsync(CancellationToken.None);

        // Assert
        Assert.NotNull(saved);
        Assert.Equal("admin@teste.com", saved!.Email);
        Assert.Equal(UsuarioRoles.Admin, saved.Role);
        Assert.Equal("hash-admin", saved.SenhaHash);
        assinatura.Verify(a => a.CriarNoMinimoAsync(saved.Id, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task SeedAsync_QuandoExisteComoUser_PromoveSemTrocarSenha()
    {
        // Arrange
        var existing = Usuario.Criar("admin@teste.com", "hash-original");
        var gateway = new Mock<IUsuarioGateway>();
        gateway.Setup(g => g.GetByEmailAsync("admin@teste.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(existing);
        gateway.Setup(g => g.UpdateAsync(existing, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var hasher = new Mock<IPasswordHasher>();
        var assinatura = new Mock<IAssinaturaClient>();
        assinatura.Setup(a => a.CriarNoMinimoAsync(existing.Id, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        var seeder = CreateSeeder(gateway, hasher, assinatura, "senha-nova");

        // Act
        await seeder.SeedAsync(CancellationToken.None);

        // Assert
        Assert.Equal(UsuarioRoles.Admin, existing.Role);
        Assert.Equal("hash-original", existing.SenhaHash);
        hasher.Verify(h => h.HashPassword(It.IsAny<string>()), Times.Never);
        gateway.Verify(g => g.UpdateAsync(existing, It.IsAny<CancellationToken>()), Times.Once);
        gateway.Verify(g => g.AddAsync(It.IsAny<Usuario>(), It.IsAny<CancellationToken>()), Times.Never);
        assinatura.Verify(a => a.CriarNoMinimoAsync(existing.Id, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task SeedAsync_QuandoJaAdmin_NaoAtualizaEGaranteAssinatura()
    {
        // Arrange
        var existing = Usuario.CriarAdmin("admin@teste.com", "hash");
        var gateway = new Mock<IUsuarioGateway>();
        gateway.Setup(g => g.GetByEmailAsync("admin@teste.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(existing);
        var assinatura = new Mock<IAssinaturaClient>();
        assinatura.Setup(a => a.CriarNoMinimoAsync(existing.Id, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        var seeder = CreateSeeder(gateway, assinatura, senha: "senha-admin");

        // Act
        await seeder.SeedAsync(CancellationToken.None);

        // Assert
        gateway.Verify(g => g.UpdateAsync(It.IsAny<Usuario>(), It.IsAny<CancellationToken>()), Times.Never);
        gateway.Verify(g => g.AddAsync(It.IsAny<Usuario>(), It.IsAny<CancellationToken>()), Times.Never);
        assinatura.Verify(a => a.CriarNoMinimoAsync(existing.Id, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task SeedAsync_QuandoAssinaturaFalha_Lanca()
    {
        // Arrange
        var existing = Usuario.CriarAdmin("admin@teste.com", "hash");
        var gateway = new Mock<IUsuarioGateway>();
        gateway.Setup(g => g.GetByEmailAsync("admin@teste.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(existing);
        var assinatura = new Mock<IAssinaturaClient>();
        assinatura.Setup(a => a.CriarNoMinimoAsync(existing.Id, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new AssinaturaUnavailableException("down"));
        var seeder = CreateSeeder(gateway, assinatura, senha: "senha-admin");

        // Act / Assert
        await Assert.ThrowsAsync<AssinaturaUnavailableException>(() =>
            seeder.SeedAsync(CancellationToken.None));
    }

    [Fact]
    public async Task SeedAsync_EmailVazio_UsaDefault()
    {
        // Arrange
        var gateway = new Mock<IUsuarioGateway>();
        gateway.Setup(g => g.GetByEmailAsync("admin@teste.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync((Usuario?)null);
        gateway.Setup(g => g.AddAsync(It.IsAny<Usuario>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        var hasher = new Mock<IPasswordHasher>();
        hasher.Setup(h => h.HashPassword("senha-admin")).Returns("hash");
        var assinatura = new Mock<IAssinaturaClient>();
        assinatura.Setup(a => a.CriarNoMinimoAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var seeder = new AdminSeeder(
            gateway.Object,
            hasher.Object,
            assinatura.Object,
            Options.Create(new SeedAdminOptions { Email = "  ", Senha = "senha-admin" }));

        // Act
        await seeder.SeedAsync(CancellationToken.None);

        // Assert
        gateway.Verify(g => g.GetByEmailAsync("admin@teste.com", It.IsAny<CancellationToken>()), Times.Once);
        assinatura.Verify(
            a => a.CriarNoMinimoAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    private static AdminSeeder CreateSeeder(
        Mock<IUsuarioGateway> gateway,
        Mock<IAssinaturaClient> assinatura,
        string senha) =>
        CreateSeeder(gateway, new Mock<IPasswordHasher>(), assinatura, senha);

    private static AdminSeeder CreateSeeder(
        Mock<IUsuarioGateway> gateway,
        Mock<IPasswordHasher> hasher,
        Mock<IAssinaturaClient> assinatura,
        string senha) =>
        new(
            gateway.Object,
            hasher.Object,
            assinatura.Object,
            Options.Create(new SeedAdminOptions
            {
                Email = SeedAdminOptions.DefaultEmail,
                Senha = senha
            }));
}
