using Application.Abstractions.Clients;
using Application.Abstractions.Gateways;
using Application.Abstractions.Services;
using Application.UseCases.Usuario.Commands.RegistrarUsuario;
using Domain.Exceptions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using UsuarioEntity = Domain.Entities.Usuario;

namespace UnitTests.Application.UseCases.Usuario.Commands.RegistrarUsuario;

public sealed class RegistrarUsuarioCommandHandlerTests
{
    [Fact]
    public async Task Handle_QuandoEmailLivre_PersisteERetornaToken()
    {
        // Arrange
        var gateway = new Mock<IUsuarioGateway>();
        var hasher = new Mock<IPasswordHasher>();
        var jwt = new Mock<IJwtIssuer>();
        var assinatura = new Mock<IAssinaturaClient>();

        gateway.Setup(g => g.ExistsByEmailAsync("user@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        hasher.Setup(h => h.HashPassword("senha")).Returns("hashed");
        jwt.Setup(j => j.IssueUsuarioToken(It.IsAny<Guid>(), It.IsAny<string>())).Returns("token");
        assinatura.Setup(a => a.CriarNoMinimoAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        UsuarioEntity? saved = null;
        gateway.Setup(g => g.AddAsync(It.IsAny<UsuarioEntity>(), It.IsAny<CancellationToken>()))
            .Callback<UsuarioEntity, CancellationToken>((u, _) => saved = u)
            .Returns(Task.CompletedTask);

        var handler = CreateHandler(gateway, hasher, jwt, assinatura);

        // Act
        var result = await handler.Handle(
            new RegistrarUsuarioCommand { Email = "User@Example.com", Senha = "senha" },
            CancellationToken.None);

        // Assert
        Assert.Equal("token", result.Token);
        Assert.NotNull(saved);
        Assert.Equal("user@example.com", saved!.Email);
        Assert.Equal("hashed", saved.SenhaHash);
        Assert.Equal("user", saved.Role);
        jwt.Verify(j => j.IssueUsuarioToken(saved.Id, saved.Role), Times.Once);
        assinatura.Verify(a => a.CriarNoMinimoAsync(saved.Id, It.IsAny<CancellationToken>()), Times.Once);
        gateway.Verify(g => g.DeleteAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_QuandoEmailDuplicado_LancaConflict()
    {
        // Arrange
        var gateway = new Mock<IUsuarioGateway>();
        gateway.Setup(g => g.ExistsByEmailAsync("user@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        var assinatura = new Mock<IAssinaturaClient>();

        var handler = CreateHandler(
            gateway,
            new Mock<IPasswordHasher>(),
            new Mock<IJwtIssuer>(),
            assinatura);

        // Act / Assert
        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            handler.Handle(
                new RegistrarUsuarioCommand { Email = "user@example.com", Senha = "senha" },
                CancellationToken.None));
        assinatura.Verify(
            a => a.CriarNoMinimoAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_QuandoAssinaturaFalha_RemoveUsuarioELanca()
    {
        // Arrange
        var gateway = new Mock<IUsuarioGateway>();
        var hasher = new Mock<IPasswordHasher>();
        var jwt = new Mock<IJwtIssuer>();
        var assinatura = new Mock<IAssinaturaClient>();

        gateway.Setup(g => g.ExistsByEmailAsync("user@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        hasher.Setup(h => h.HashPassword("senha")).Returns("hashed");
        UsuarioEntity? saved = null;
        gateway.Setup(g => g.AddAsync(It.IsAny<UsuarioEntity>(), It.IsAny<CancellationToken>()))
            .Callback<UsuarioEntity, CancellationToken>((u, _) => saved = u)
            .Returns(Task.CompletedTask);
        gateway.Setup(g => g.DeleteAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        assinatura.Setup(a => a.CriarNoMinimoAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new AssinaturaUnavailableException("down"));

        var handler = CreateHandler(gateway, hasher, jwt, assinatura);

        // Act / Assert
        await Assert.ThrowsAsync<AssinaturaUnavailableException>(() =>
            handler.Handle(
                new RegistrarUsuarioCommand { Email = "user@example.com", Senha = "senha" },
                CancellationToken.None));
        Assert.NotNull(saved);
        gateway.Verify(g => g.DeleteAsync(saved!.Id, CancellationToken.None), Times.Once);
        jwt.Verify(j => j.IssueUsuarioToken(It.IsAny<Guid>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task Handle_QuandoRemocaoFalha_AindaLancaAssinaturaIndisponivel()
    {
        // Arrange
        var gateway = new Mock<IUsuarioGateway>();
        var hasher = new Mock<IPasswordHasher>();
        var assinatura = new Mock<IAssinaturaClient>();

        gateway.Setup(g => g.ExistsByEmailAsync("user@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        hasher.Setup(h => h.HashPassword("senha")).Returns("hashed");
        gateway.Setup(g => g.AddAsync(It.IsAny<UsuarioEntity>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        gateway.Setup(g => g.DeleteAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("db"));
        assinatura.Setup(a => a.CriarNoMinimoAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new HttpRequestException("timeout"));

        var handler = CreateHandler(gateway, hasher, new Mock<IJwtIssuer>(), assinatura);

        // Act / Assert
        await Assert.ThrowsAsync<AssinaturaUnavailableException>(() =>
            handler.Handle(
                new RegistrarUsuarioCommand { Email = "user@example.com", Senha = "senha" },
                CancellationToken.None));
    }

    private static RegistrarUsuarioCommandHandler CreateHandler(
        Mock<IUsuarioGateway> gateway,
        Mock<IPasswordHasher> hasher,
        Mock<IJwtIssuer> jwt,
        Mock<IAssinaturaClient> assinatura) =>
        new(
            gateway.Object,
            hasher.Object,
            jwt.Object,
            assinatura.Object,
            NullLogger<RegistrarUsuarioCommandHandler>.Instance);
}
