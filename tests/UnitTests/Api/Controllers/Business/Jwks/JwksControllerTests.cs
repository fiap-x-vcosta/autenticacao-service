using Api.Controllers.Business.Jwks;
using Application.Abstractions.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace UnitTests.Api.Controllers.Business.Jwks;

public sealed class JwksControllerTests
{
    [Fact]
    public void GetJwks_RetornaOk()
    {
        // Arrange
        var jwt = new Mock<IJwtIssuer>();
        jwt.Setup(j => j.GetJwks()).Returns(new { keys = Array.Empty<object>() });
        var controller = new JwksController(jwt.Object);

        // Act
        var result = controller.GetJwks();

        // Assert
        Assert.IsType<OkObjectResult>(result);
    }
}
