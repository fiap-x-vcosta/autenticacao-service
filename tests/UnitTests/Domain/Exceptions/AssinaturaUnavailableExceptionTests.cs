using Domain.Exceptions;

namespace UnitTests.Domain.Exceptions;

public sealed class AssinaturaUnavailableExceptionTests
{
    [Fact]
    public void Construtor_PropagaMensagem()
    {
        // Arrange / Act
        var ex = new AssinaturaUnavailableException("assinatura indisponivel");

        // Assert
        Assert.Equal("assinatura indisponivel", ex.Message);
        Assert.IsType<DomainException>(ex, exactMatch: false);
        Assert.Null(ex.InnerException);
    }

    [Fact]
    public void Construtor_ComInner_GuardaCausa()
    {
        // Arrange
        var inner = new HttpRequestException("timeout");

        // Act
        var ex = new AssinaturaUnavailableException("assinatura indisponivel", inner);

        // Assert
        Assert.Equal("assinatura indisponivel", ex.Message);
        Assert.Same(inner, ex.InnerException);
    }
}
