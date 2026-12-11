using Application.Abstractions.Gateways;
using Application.UseCases.Usuario.Queries.ObterEmailPorUserId;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using UsuarioEntity = Domain.Entities.Usuario;

namespace UnitTests.Application.UseCases.Usuario.Queries.ObterEmailPorUserId;

public sealed class ObterEmailPorUserIdQueryHandlerTests
{
    [Fact]
    public async Task Handle_QuandoExiste_RetornaEmail()
    {
        // Arrange
        var usuario = UsuarioEntity.Criar("user@example.com", "hash");
        var gateway = new Mock<IUsuarioGateway>();
        gateway.Setup(g => g.GetByIdAsync(usuario.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(usuario);

        var handler = new ObterEmailPorUserIdQueryHandler(
            gateway.Object,
            NullLogger<ObterEmailPorUserIdQueryHandler>.Instance);

        // Act
        var email = await handler.Handle(
            new ObterEmailPorUserIdQuery { UserId = usuario.Id },
            CancellationToken.None);

        // Assert
        Assert.Equal("user@example.com", email);
    }

    [Fact]
    public async Task Handle_QuandoNaoExiste_RetornaNull()
    {
        // Arrange
        var gateway = new Mock<IUsuarioGateway>();
        gateway.Setup(g => g.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((UsuarioEntity?)null);

        var handler = new ObterEmailPorUserIdQueryHandler(
            gateway.Object,
            NullLogger<ObterEmailPorUserIdQueryHandler>.Instance);

        // Act
        var email = await handler.Handle(
            new ObterEmailPorUserIdQuery { UserId = Guid.NewGuid() },
            CancellationToken.None);

        // Assert
        Assert.Null(email);
    }
}
