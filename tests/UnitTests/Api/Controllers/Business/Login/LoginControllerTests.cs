using Api.Contracts.Validation;
using Api.Controllers.Business.Login;
using Api.Presenters;
using Application.UseCases.Usuario.Commands.Login;
using Application.UseCases.Usuario.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace UnitTests.Api.Controllers.Business.Login;

public sealed class LoginControllerTests
{
    [Fact]
    public async Task Login_RequestInvalido_RetornaBadRequest()
    {
        // Arrange
        var validator = new Mock<IValidator<LoginRequest>>();
        validator.Setup(v => v.Validate(It.IsAny<LoginRequest>()))
            .Returns(new ValidationResult { Errors = { "erro" } });

        var controller = new LoginController(
            Mock.Of<IMediator>(),
            new TokenPresenter(),
            validator.Object);

        // Act
        var result = await controller.Login(new LoginRequest(), CancellationToken.None);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Login_Valido_RetornaOkComToken()
    {
        // Arrange
        var mediator = new Mock<IMediator>();
        mediator
            .Setup(m => m.Send(It.IsAny<LoginCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new TokenResponse { Token = "tok" });

        var validator = new Mock<IValidator<LoginRequest>>();
        validator.Setup(v => v.Validate(It.IsAny<LoginRequest>()))
            .Returns(new ValidationResult());

        var controller = new LoginController(mediator.Object, new TokenPresenter(), validator.Object);

        // Act
        var result = await controller.Login(
            new LoginRequest { Email = "a@b.com", Senha = "x" },
            CancellationToken.None);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(ok.Value);
    }
}
