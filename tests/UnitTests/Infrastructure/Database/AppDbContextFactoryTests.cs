using Infrastructure.Database;

namespace UnitTests.Infrastructure.Database;

public sealed class AppDbContextFactoryTests
{
    private static readonly object EnvLock = new();

    [Fact]
    public void CreateDbContext_ComConnectionString_RetornaContexto()
    {
        lock (EnvLock)
        {
            // Arrange
            const string envName = "ConnectionStrings__DefaultConnection";
            var previous = Environment.GetEnvironmentVariable(envName);
            Environment.SetEnvironmentVariable(
                envName,
                "Host=localhost;Database=autenticacao;Username=postgres");

            try
            {
                // Act
                using var db = new AppDbContextFactory().CreateDbContext([]);

                // Assert
                Assert.NotNull(db);
            }
            finally
            {
                Environment.SetEnvironmentVariable(envName, previous);
            }
        }
    }

    [Fact]
    public void CreateDbContext_SemConnectionString_Lanca()
    {
        lock (EnvLock)
        {
            // Arrange
            const string envName = "ConnectionStrings__DefaultConnection";
            var previous = Environment.GetEnvironmentVariable(envName);
            Environment.SetEnvironmentVariable(envName, null);

            try
            {
                // Act / Assert
                Assert.Throws<InvalidOperationException>(
                    () => new AppDbContextFactory().CreateDbContext([]));
            }
            finally
            {
                Environment.SetEnvironmentVariable(envName, previous);
            }
        }
    }
}
