using Api.Presenters;
using Application.UseCases.Usuario.Queries.ListarUsuarios;

namespace UnitTests.Api.Presenters;

public sealed class UsuarioListPresenterTests
{
    [Fact]
    public void Present_MapeiaCampos()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var criadoEm = new DateTime(2026, 12, 23, 0, 0, 0, DateTimeKind.Utc);
        var result = new ListarUsuariosResult(
            [new UsuarioListItem(userId, "a@b.com", "admin", criadoEm)],
            "next",
            "prev",
            3,
            1,
            20);

        // Act
        var vm = new UsuarioListPresenter().Present(result);

        // Assert
        Assert.Single(vm.Items);
        Assert.Equal(userId, vm.Items[0].UserId);
        Assert.Equal("a@b.com", vm.Items[0].Email);
        Assert.Equal("admin", vm.Items[0].Role);
        Assert.Equal(criadoEm, vm.Items[0].CriadoEm);
        Assert.Equal("next", vm.NextCursor);
        Assert.Equal("prev", vm.PrevCursor);
        Assert.Equal(3, vm.TotalCount);
        Assert.Equal(1, vm.TotalPages);
        Assert.Equal(20, vm.Limit);
    }
}
