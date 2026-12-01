using Api.Presenters;
using Application.UseCases.Usuario.Responses;

namespace UnitTests.Api.Presenters;

public sealed class TokenPresenterTests
{
    [Fact]
    public void Present_MapeiaToken()
    {
        // Arrange
        var presenter = new TokenPresenter();

        // Act
        var vm = presenter.Present(new TokenResponse { Token = "abc" });

        // Assert
        Assert.Equal("abc", vm.Token);
    }
}
