using Application.Abstractions.Gateways;
using Application.UseCases.Usuario.Queries.ListarUsuarios;
using Moq;
using UsuarioEntity = Domain.Entities.Usuario;

namespace UnitTests.Application.UseCases.Usuario.Queries.ListarUsuarios;

public sealed class ListarUsuariosQueryHandlerTests
{
    [Fact]
    public async Task Handle_ComPagina_RetornaTotais()
    {
        // Arrange
        var usuario = UsuarioEntity.Criar("user@example.com", "hash");
        var gateway = new Mock<IUsuarioGateway>();
        gateway.Setup(g => g.ListAsync(20, null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new UsuarioListPage([usuario], "next", null, 21));

        var handler = new ListarUsuariosQueryHandler(gateway.Object);

        // Act
        var result = await handler.Handle(new ListarUsuariosQuery(20, null, null), CancellationToken.None);

        // Assert
        Assert.Single(result.Items);
        Assert.Equal(usuario.Id, result.Items[0].UserId);
        Assert.Equal("user@example.com", result.Items[0].Email);
        Assert.Equal("user", result.Items[0].Role);
        Assert.Equal("next", result.NextCursor);
        Assert.Null(result.PrevCursor);
        Assert.Equal(21, result.TotalCount);
        Assert.Equal(2, result.TotalPages);
        Assert.Equal(20, result.Limit);
    }

    [Fact]
    public async Task Handle_SemItens_TotalPagesZero()
    {
        // Arrange
        var gateway = new Mock<IUsuarioGateway>();
        gateway.Setup(g => g.ListAsync(20, null, "ana", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new UsuarioListPage([], null, null, 0));

        var handler = new ListarUsuariosQueryHandler(gateway.Object);

        // Act
        var result = await handler.Handle(new ListarUsuariosQuery(20, null, "  ANA  "), CancellationToken.None);

        // Assert
        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalPages);
        gateway.Verify(g => g.ListAsync(20, null, "ana", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(51)]
    public async Task Handle_LimitInvalido_Lanca(int limit)
    {
        // Arrange
        var handler = new ListarUsuariosQueryHandler(Mock.Of<IUsuarioGateway>());

        // Act / Assert
        await Assert.ThrowsAsync<ArgumentException>(() =>
            handler.Handle(new ListarUsuariosQuery(limit, null, null), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_EmailLongo_Lanca()
    {
        // Arrange
        var handler = new ListarUsuariosQueryHandler(Mock.Of<IUsuarioGateway>());
        var email = new string('a', 321);

        // Act / Assert
        await Assert.ThrowsAsync<ArgumentException>(() =>
            handler.Handle(new ListarUsuariosQuery(20, null, email), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_EmailEmBranco_NaoFiltra()
    {
        // Arrange
        var gateway = new Mock<IUsuarioGateway>();
        gateway.Setup(g => g.ListAsync(20, null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new UsuarioListPage([], null, null, 0));
        var handler = new ListarUsuariosQueryHandler(gateway.Object);

        // Act
        var result = await handler.Handle(new ListarUsuariosQuery(20, null, "   "), CancellationToken.None);

        // Assert
        Assert.Empty(result.Items);
        gateway.Verify(g => g.ListAsync(20, null, null, It.IsAny<CancellationToken>()), Times.Once);
    }
}
