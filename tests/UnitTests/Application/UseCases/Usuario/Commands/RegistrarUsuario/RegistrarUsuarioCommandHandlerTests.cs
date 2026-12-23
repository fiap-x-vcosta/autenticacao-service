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

        gateway.Setup(g => g.ExistsByEmailAsync("user@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        hasher.Setup(h => h.HashPassword("senha")).Returns("hashed");
        jwt.Setup(j => j.IssueUsuarioToken(It.IsAny<Guid>(), It.IsAny<string>())).Returns("token");

        UsuarioEntity? saved = null;
        gateway.Setup(g => g.AddAsync(It.IsAny<UsuarioEntity>(), It.IsAny<CancellationToken>()))
            .Callback<UsuarioEntity, CancellationToken>((u, _) => saved = u)
            .Returns(Task.CompletedTask);

        var handler = new RegistrarUsuarioCommandHandler(
            gateway.Object,
            hasher.Object,
            jwt.Object,
            NullLogger<RegistrarUsuarioCommandHandler>.Instance);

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
    }

    [Fact]
    public async Task Handle_QuandoEmailDuplicado_LancaConflict()
    {
        // Arrange
        var gateway = new Mock<IUsuarioGateway>();
        gateway.Setup(g => g.ExistsByEmailAsync("user@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var handler = new RegistrarUsuarioCommandHandler(
            gateway.Object,
            Mock.Of<IPasswordHasher>(),
            Mock.Of<IJwtIssuer>(),
            NullLogger<RegistrarUsuarioCommandHandler>.Instance);

        // Act / Assert
        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            handler.Handle(
                new RegistrarUsuarioCommand { Email = "user@example.com", Senha = "senha" },
                CancellationToken.None));
    }
}
