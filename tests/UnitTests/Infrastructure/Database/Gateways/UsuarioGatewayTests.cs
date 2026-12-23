using Domain.Entities;
using Infrastructure.Database;
using Infrastructure.Database.Gateways;
using Microsoft.EntityFrameworkCore;

namespace UnitTests.Infrastructure.Database.Gateways;

public sealed class UsuarioGatewayTests
{
    private static AppDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N"))
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task Add_GetByEmail_GetById_Exists_RoundTrip()
    {
        // Arrange
        await using var db = CreateDb();
        var gateway = new UsuarioGateway(db);
        var usuario = Usuario.Criar("User@Example.com", "hash");

        // Act
        await gateway.AddAsync(usuario, CancellationToken.None);
        var byEmail = await gateway.GetByEmailAsync("user@example.com", CancellationToken.None);
        var byId = await gateway.GetByIdAsync(usuario.Id, CancellationToken.None);
        var exists = await gateway.ExistsByEmailAsync("USER@example.com", CancellationToken.None);
        var missing = await gateway.GetByEmailAsync("outro@example.com", CancellationToken.None);

        // Assert
        Assert.NotNull(byEmail);
        Assert.Equal(usuario.Id, byEmail.Id);
        Assert.Equal(UsuarioRoles.User, byEmail.Role);
        Assert.NotNull(byId);
        Assert.Equal(UsuarioRoles.User, byId.Role);
        Assert.True(exists);
        Assert.Null(missing);
    }
}
