using Api.Controllers.Business.Login;

namespace UnitTests.Api.Controllers.Business.Login;

public sealed class LoginRequestValidatorTests
{
    [Fact]
    public void Validate_CamposVazios_Invalido()
    {
        // Arrange
        var validator = new LoginRequestValidator();

        // Act
        var result = validator.Validate(new LoginRequest());

        // Assert
        Assert.False(result.IsValid);
        Assert.Equal(2, result.Errors.Count);
    }

    [Fact]
    public void Validate_Valido()
    {
        // Arrange
        var validator = new LoginRequestValidator();

        // Act
        var result = validator.Validate(new LoginRequest { Email = "a@b.com", Senha = "x" });

        // Assert
        Assert.True(result.IsValid);
    }
}
