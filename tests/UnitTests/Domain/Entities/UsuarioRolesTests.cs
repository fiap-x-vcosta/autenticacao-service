using Domain.Entities;

namespace UnitTests.Domain.Entities;

public sealed class UsuarioRolesTests
{
    [Theory]
    [InlineData(UsuarioRoles.User)]
    [InlineData(UsuarioRoles.Admin)]
    public void IsValid_ComRoleConhecida_RetornaTrue(string role)
    {
        // Arrange / Act
        var valid = UsuarioRoles.IsValid(role);

        // Assert
        Assert.True(valid);
    }

    [Theory]
    [InlineData("")]
    [InlineData("Admin")]
    [InlineData("root")]
    public void IsValid_ComRoleDesconhecida_RetornaFalse(string role)
    {
        // Arrange / Act
        var valid = UsuarioRoles.IsValid(role);

        // Assert
        Assert.False(valid);
    }
}
