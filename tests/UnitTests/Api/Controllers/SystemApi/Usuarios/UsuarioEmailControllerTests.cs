using Api.Controllers.SystemApi.Usuarios;
using Api.Presenters;
using Application.UseCases.Usuario.Queries.ObterEmailPorUserId;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace UnitTests.Api.Controllers.SystemApi.Usuarios;

public sealed class UsuarioEmailControllerTests
{
    [Fact]
    public async Task GetEmail_QuandoExiste_RetornaOk()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var mediator = new Mock<IMediator>();
        mediator
            .Setup(m => m.Send(It.IsAny<ObterEmailPorUserIdQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("a@b.com");

        var controller = new UsuarioEmailController(mediator.Object, new EmailPresenter());

        // Act
        var result = await controller.GetEmail(userId, CancellationToken.None);

        // Assert
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task GetEmail_QuandoNaoExiste_RetornaNotFound()
    {
        // Arrange
        var mediator = new Mock<IMediator>();
        mediator
            .Setup(m => m.Send(It.IsAny<ObterEmailPorUserIdQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((string?)null);

        var controller = new UsuarioEmailController(mediator.Object, new EmailPresenter());

        // Act
        var result = await controller.GetEmail(Guid.NewGuid(), CancellationToken.None);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }
}
