using Domain.Entities;

namespace UnitTests.Domain.Entities;

public sealed class UsuarioTests
{
    [Fact]
    public void Criar_NormalizaEmail_EGeraId()
    {
        // Arrange
        const string email = "User@Example.COM";
        const string hash = "hash";

        // Act
        var usuario = Usuario.Criar(email, hash);

        // Assert
        Assert.Equal("user@example.com", usuario.Email);
        Assert.Equal(hash, usuario.SenhaHash);
        Assert.Equal(UsuarioRoles.User, usuario.Role);
        Assert.NotEqual(Guid.Empty, usuario.Id);
        Assert.True(usuario.CriadoEm <= DateTime.UtcNow);
    }

    [Fact]
    public void CriarAdmin_DefineRoleAdmin()
    {
        // Arrange / Act
        var usuario = Usuario.CriarAdmin("Admin@teste.com", "hash");

        // Assert
        Assert.Equal("admin@teste.com", usuario.Email);
        Assert.Equal(UsuarioRoles.Admin, usuario.Role);
    }

    [Fact]
    public void PromoverParaAdmin_AlteraRole()
    {
        // Arrange
        var usuario = Usuario.Criar("user@example.com", "hash");

        // Act
        usuario.PromoverParaAdmin();

        // Assert
        Assert.Equal(UsuarioRoles.Admin, usuario.Role);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("sem-arroba")]
    [InlineData("@semlocal.com")]
    [InlineData("semdominio@")]
    [InlineData("a@b")]
    public void Criar_ComEmailInvalido_Lanca(string email)
    {
        // Arrange / Act / Assert
        Assert.ThrowsAny<ArgumentException>(() => Usuario.Criar(email, "hash"));
    }
}
