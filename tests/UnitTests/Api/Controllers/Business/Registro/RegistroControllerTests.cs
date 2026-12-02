using Api.Contracts.Validation;
using Api.Controllers.Business.Registro;
using Api.Presenters;
using Application.UseCases.Usuario.Commands.RegistrarUsuario;
using Application.UseCases.Usuario.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace UnitTests.Api.Controllers.Business.Registro;

public sealed class RegistroControllerTests
{
    [Fact]
    public async Task Registrar_Valido_RetornaOk()
    {
        // Arrange
        var mediator = new Mock<IMediator>();
        mediator
            .Setup(m => m.Send(It.IsAny<RegistrarUsuarioCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new TokenResponse { Token = "tok" });

        var validator = new Mock<IValidator<RegistroRequest>>();
        validator.Setup(v => v.Validate(It.IsAny<RegistroRequest>()))
            .Returns(new ValidationResult());

        var controller = new RegistroController(mediator.Object, new TokenPresenter(), validator.Object);

        // Act
        var result = await controller.Registrar(
            new RegistroRequest { Email = "a@b.com", Senha = "x" },
            CancellationToken.None);

        // Assert
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task Registrar_Invalido_RetornaBadRequest()
    {
        // Arrange
        var mediator = new Mock<IMediator>();
        var validator = new Mock<IValidator<RegistroRequest>>();
        validator.Setup(v => v.Validate(It.IsAny<RegistroRequest>()))
            .Returns(new ValidationResult { Errors = { "email obrigatório" } });

        var controller = new RegistroController(mediator.Object, new TokenPresenter(), validator.Object);

        // Act
        var result = await controller.Registrar(
            new RegistroRequest { Email = "", Senha = "" },
            CancellationToken.None);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);
        mediator.Verify(
            m => m.Send(It.IsAny<RegistrarUsuarioCommand>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
