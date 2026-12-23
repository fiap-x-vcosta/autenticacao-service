using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;
using Infrastructure.Services;
using Microsoft.Extensions.Options;

namespace UnitTests.Infrastructure.Services;

public sealed class JwtIssuerTests
{
    [Fact]
    public void IssueUsuarioToken_AssinaComClaimsEsperados()
    {
        // Arrange
        using var rsa = RSA.Create(2048);
        var pem = rsa.ExportRSAPrivateKeyPem();
        var options = Options.Create(new JwtIssuerOptions
        {
            SigningKeyPem = pem,
            Issuer = "autenticacao-service",
            Audience = "fiap-x",
            KeyId = "test-kid",
            LifetimeMinutes = 60
        });
        using var issuer = new JwtIssuer(options);
        var userId = Guid.NewGuid();

        // Act
        var token = issuer.IssueUsuarioToken(userId, "user");

        // Assert
        var handler = new JwtSecurityTokenHandler { MapInboundClaims = false };
        var jwt = handler.ReadJwtToken(token);
        Assert.Equal("autenticacao-service", jwt.Issuer);
        Assert.Contains("fiap-x", jwt.Audiences);
        Assert.Equal(userId.ToString("D"), jwt.Subject);
        Assert.Equal("user", jwt.Claims.Single(c => c.Type == "role").Value);
        Assert.Equal("test-kid", jwt.Header.Kid);
    }

    [Fact]
    public void GetJwks_RetornaChavePublica()
    {
        // Arrange
        using var rsa = RSA.Create(2048);
        var options = Options.Create(new JwtIssuerOptions
        {
            SigningKeyPem = rsa.ExportRSAPrivateKeyPem(),
            Issuer = "autenticacao-service",
            Audience = "fiap-x",
            KeyId = "test-kid"
        });
        using var issuer = new JwtIssuer(options);

        // Act
        var jwks = issuer.GetJwks();

        // Assert
        var json = System.Text.Json.JsonSerializer.Serialize(jwks);
        Assert.Contains("test-kid", json, StringComparison.Ordinal);
        Assert.Contains("RSA", json, StringComparison.Ordinal);
    }

    [Fact]
    public void Ctor_SemPem_Lanca()
    {
        // Arrange
        var options = Options.Create(new JwtIssuerOptions
        {
            SigningKeyPem = "",
            Issuer = "autenticacao-service",
            Audience = "fiap-x"
        });

        // Act / Assert
        Assert.Throws<InvalidOperationException>(() => new JwtIssuer(options));
    }

    [Fact]
    public void Ctor_SemIssuer_Lanca()
    {
        // Arrange
        using var rsa = RSA.Create(2048);
        var options = Options.Create(new JwtIssuerOptions
        {
            SigningKeyPem = rsa.ExportRSAPrivateKeyPem(),
            Issuer = "",
            Audience = "fiap-x"
        });

        // Act / Assert
        Assert.Throws<InvalidOperationException>(() => new JwtIssuer(options));
    }

    [Fact]
    public void Ctor_SemAudience_Lanca()
    {
        // Arrange
        using var rsa = RSA.Create(2048);
        var options = Options.Create(new JwtIssuerOptions
        {
            SigningKeyPem = rsa.ExportRSAPrivateKeyPem(),
            Issuer = "autenticacao-service",
            Audience = ""
        });

        // Act / Assert
        Assert.Throws<InvalidOperationException>(() => new JwtIssuer(options));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void IssueUsuarioToken_SemRole_Lanca(string role)
    {
        // Arrange
        using var rsa = RSA.Create(2048);
        var options = Options.Create(new JwtIssuerOptions
        {
            SigningKeyPem = rsa.ExportRSAPrivateKeyPem(),
            Issuer = "autenticacao-service",
            Audience = "fiap-x",
            KeyId = "test-kid"
        });
        using var issuer = new JwtIssuer(options);

        // Act / Assert
        Assert.Throws<ArgumentException>(() => issuer.IssueUsuarioToken(Guid.NewGuid(), role));
    }

    [Fact]
    public void IssueUsuarioToken_RoleInvalida_Lanca()
    {
        // Arrange
        using var rsa = RSA.Create(2048);
        var options = Options.Create(new JwtIssuerOptions
        {
            SigningKeyPem = rsa.ExportRSAPrivateKeyPem(),
            Issuer = "autenticacao-service",
            Audience = "fiap-x",
            KeyId = "test-kid"
        });
        using var issuer = new JwtIssuer(options);

        // Act / Assert
        Assert.Throws<ArgumentException>(() => issuer.IssueUsuarioToken(Guid.NewGuid(), "root"));
    }

    [Fact]
    public void IssueUsuarioToken_Admin_EmiteClaimRole()
    {
        // Arrange
        using var rsa = RSA.Create(2048);
        var options = Options.Create(new JwtIssuerOptions
        {
            SigningKeyPem = rsa.ExportRSAPrivateKeyPem(),
            Issuer = "autenticacao-service",
            Audience = "fiap-x",
            KeyId = "test-kid",
            LifetimeMinutes = 60
        });
        using var issuer = new JwtIssuer(options);

        // Act
        var token = issuer.IssueUsuarioToken(Guid.NewGuid(), "admin");

        // Assert
        var handler = new JwtSecurityTokenHandler { MapInboundClaims = false };
        var jwt = handler.ReadJwtToken(token);
        Assert.Equal("admin", jwt.Claims.Single(c => c.Type == "role").Value);
    }

    [Fact]
    public void Ctor_AceitaPemComEscapes()
    {
        // Arrange
        using var rsa = RSA.Create(2048);
        var pem = rsa.ExportRSAPrivateKeyPem().Replace("\n", "\\n", StringComparison.Ordinal);
        var options = Options.Create(new JwtIssuerOptions
        {
            SigningKeyPem = pem,
            Issuer = "autenticacao-service",
            Audience = "fiap-x"
        });

        // Act
        using var issuer = new JwtIssuer(options);
        var token = issuer.IssueUsuarioToken(Guid.NewGuid(), "user");

        // Assert
        Assert.False(string.IsNullOrWhiteSpace(token));
    }
}

