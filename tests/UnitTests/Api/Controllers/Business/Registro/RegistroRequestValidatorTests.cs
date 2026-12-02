using Api.Controllers.Business.Registro;

namespace UnitTests.Api.Controllers.Business.Registro;

public sealed class RegistroRequestValidatorTests
{
    [Fact]
    public void Validate_CamposVazios_Invalido()
    {
        // Arrange
        var validator = new RegistroRequestValidator();

        // Act
        var result = validator.Validate(new RegistroRequest());

        // Assert
        Assert.False(result.IsValid);
        Assert.Equal(2, result.Errors.Count);
    }
}
