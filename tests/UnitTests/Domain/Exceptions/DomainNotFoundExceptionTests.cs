using Domain.Exceptions;

namespace UnitTests.Domain.Exceptions;

public sealed class DomainNotFoundExceptionTests
{
    [Fact]
    public void Construtor_PropagaMensagem()
    {
        // Arrange / Act
        var ex = new DomainNotFoundException("usuario nao encontrado");

        // Assert
        Assert.Equal("usuario nao encontrado", ex.Message);
        Assert.IsType<DomainException>(ex, exactMatch: false);
    }
}
