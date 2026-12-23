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

    [Fact]
    public async Task Update_PromoveParaAdmin()
    {
        // Arrange
        await using var db = CreateDb();
        var gateway = new UsuarioGateway(db);
        var usuario = Usuario.Criar("admin@teste.com", "hash");
        await gateway.AddAsync(usuario, CancellationToken.None);
        usuario.PromoverParaAdmin();

        // Act
        await gateway.UpdateAsync(usuario, CancellationToken.None);
        var loaded = await gateway.GetByEmailAsync("admin@teste.com", CancellationToken.None);

        // Assert
        Assert.NotNull(loaded);
        Assert.Equal(UsuarioRoles.Admin, loaded.Role);
        Assert.Equal("hash", loaded.SenhaHash);
    }

    [Fact]
    public async Task List_FiltraPorEmail_EPagina()
    {
        // Arrange
        await using var db = CreateDb();
        var gateway = new UsuarioGateway(db);
        await gateway.AddAsync(Usuario.Criar("ana@example.com", "hash"), CancellationToken.None);
        await Task.Delay(5);
        await gateway.AddAsync(Usuario.Criar("bruno@example.com", "hash"), CancellationToken.None);
        await Task.Delay(5);
        await gateway.AddAsync(Usuario.Criar("ana.maria@example.com", "hash"), CancellationToken.None);

        // Act
        var first = await gateway.ListAsync(1, null, "ana", CancellationToken.None);
        var second = await gateway.ListAsync(1, first.NextCursor, "ana", CancellationToken.None);
        var previous = await gateway.ListAsync(1, second.PrevCursor, "ana", CancellationToken.None);

        // Assert
        Assert.Equal(2, first.TotalCount);
        Assert.Single(first.Items);
        Assert.NotNull(first.NextCursor);
        Assert.Null(first.PrevCursor);
        Assert.Single(second.Items);
        Assert.Null(second.NextCursor);
        Assert.NotNull(second.PrevCursor);
        Assert.Equal(first.Items[0].Id, previous.Items[0].Id);
    }

    [Fact]
    public async Task List_CursorInvalido_Lanca()
    {
        // Arrange
        await using var db = CreateDb();
        var gateway = new UsuarioGateway(db);

        // Act / Assert
        await Assert.ThrowsAsync<ArgumentException>(() =>
            gateway.ListAsync(20, "%%%", null, CancellationToken.None));
    }

    [Fact]
    public async Task List_CursorComSortIncompativel_Lanca()
    {
        // Arrange
        await using var db = CreateDb();
        var gateway = new UsuarioGateway(db);
        var cursor = ListagemCursor.Encode(DateTime.UtcNow, Guid.NewGuid(), towardNext: true, ascending: true);

        // Act / Assert
        await Assert.ThrowsAsync<ArgumentException>(() =>
            gateway.ListAsync(20, cursor, null, CancellationToken.None));
    }

    [Fact]
    public async Task List_SemUsuarios_RetornaVazio()
    {
        // Arrange
        await using var db = CreateDb();
        var gateway = new UsuarioGateway(db);

        // Act
        var page = await gateway.ListAsync(20, null, null, CancellationToken.None);

        // Assert
        Assert.Empty(page.Items);
        Assert.Null(page.NextCursor);
        Assert.Null(page.PrevCursor);
        Assert.Equal(0, page.TotalCount);
    }

    [Fact]
    public async Task Update_QuandoNaoExiste_Lanca()
    {
        // Arrange
        await using var db = CreateDb();
        var gateway = new UsuarioGateway(db);
        var usuario = Usuario.Criar("sumiu@example.com", "hash");

        // Act / Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            gateway.UpdateAsync(usuario, CancellationToken.None));
    }

    [Fact]
    public async Task Delete_RemoveUsuario()
    {
        // Arrange
        await using var db = CreateDb();
        var gateway = new UsuarioGateway(db);
        var usuario = Usuario.Criar("apagar@example.com", "hash");
        await gateway.AddAsync(usuario, CancellationToken.None);

        // Act
        await gateway.DeleteAsync(usuario.Id, CancellationToken.None);
        var loaded = await gateway.GetByIdAsync(usuario.Id, CancellationToken.None);

        // Assert
        Assert.Null(loaded);
    }

    [Fact]
    public async Task Delete_QuandoNaoExiste_NaoLanca()
    {
        // Arrange
        await using var db = CreateDb();
        var gateway = new UsuarioGateway(db);

        // Act
        await gateway.DeleteAsync(Guid.NewGuid(), CancellationToken.None);
    }
}
