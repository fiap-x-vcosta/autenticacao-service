using Application.Abstractions.Gateways;
using Application.Abstractions.Services;
using Application.UseCases.Usuario.Commands.Login;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using UsuarioEntity = Domain.Entities.Usuario;

namespace UnitTests.Application.UseCases.Usuario.Commands.Login;

public sealed class LoginCommandHandlerTests
{
    [Fact]
    public async Task Handle_CredenciaisValidas_RetornaToken()
    {
        // Arrange
        var usuario = UsuarioEntity.Criar("user@example.com", "hash");
        var gateway = new Mock<IUsuarioGateway>();
        var hasher = new Mock<IPasswordHasher>();
        var jwt = new Mock<IJwtIssuer>();

        gateway.Setup(g => g.GetByEmailAsync("user@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(usuario);
        hasher.Setup(h => h.VerifyPassword("hash", "senha")).Returns(true);
        jwt.Setup(j => j.IssueUsuarioToken(usuario.Id, usuario.Role)).Returns("token");

        var handler = new LoginCommandHandler(
            gateway.Object,
            hasher.Object,
            jwt.Object,
            NullLogger<LoginCommandHandler>.Instance);

        // Act
        var result = await handler.Handle(
            new LoginCommand { Email = "user@example.com", Senha = "senha" },
            CancellationToken.None);

        // Assert
        Assert.Equal("token", result.Token);
    }

    [Fact]
    public async Task Handle_SenhaInvalida_LancaUnauthorized()
    {
        // Arrange
        var usuario = UsuarioEntity.Criar("user@example.com", "hash");
        var gateway = new Mock<IUsuarioGateway>();
        var hasher = new Mock<IPasswordHasher>();

        gateway.Setup(g => g.GetByEmailAsync("user@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(usuario);
        hasher.Setup(h => h.VerifyPassword("hash", "errada")).Returns(false);

        var handler = new LoginCommandHandler(
            gateway.Object,
            hasher.Object,
            Mock.Of<IJwtIssuer>(),
            NullLogger<LoginCommandHandler>.Instance);

        // Act / Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            handler.Handle(
                new LoginCommand { Email = "user@example.com", Senha = "errada" },
                CancellationToken.None));
    }
}
