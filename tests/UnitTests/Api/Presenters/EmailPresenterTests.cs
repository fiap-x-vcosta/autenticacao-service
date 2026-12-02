using Api.Presenters;

namespace UnitTests.Api.Presenters;

public sealed class EmailPresenterTests
{
    [Fact]
    public void Present_MapeiaEmail()
    {
        // Arrange
        var presenter = new EmailPresenter();

        // Act
        var vm = presenter.Present("a@b.com");

        // Assert
        Assert.Equal("a@b.com", vm.Email);
    }
}
