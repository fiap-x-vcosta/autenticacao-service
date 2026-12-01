using Infrastructure.Services;

namespace UnitTests.Infrastructure.Services;

public sealed class AspNetPasswordHasherTests
{
    [Fact]
    public void HashEVerify_RoundTrip()
    {
        // Arrange
        var hasher = new AspNetPasswordHasher();

        // Act
        var hash = hasher.HashPassword("senha-forte");
        var ok = hasher.VerifyPassword(hash, "senha-forte");
        var fail = hasher.VerifyPassword(hash, "outra");

        // Assert
        Assert.False(string.IsNullOrWhiteSpace(hash));
        Assert.True(ok);
        Assert.False(fail);
    }
}
