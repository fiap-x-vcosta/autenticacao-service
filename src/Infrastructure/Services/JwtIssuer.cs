using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Application.Abstractions.Services;
using Domain.Entities;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Services;

public sealed class JwtIssuer : IJwtIssuer, IDisposable
{
    private readonly JwtIssuerOptions _options;
    private readonly RSA _rsa;
    private readonly SigningCredentials _signingCredentials;

    public JwtIssuer(IOptions<JwtIssuerOptions> options)
    {
        _options = options.Value;
        if (string.IsNullOrWhiteSpace(_options.SigningKeyPem))
        {
            throw new InvalidOperationException("Jwt:SigningKeyPem é obrigatório.");
        }

        if (string.IsNullOrWhiteSpace(_options.Issuer))
        {
            throw new InvalidOperationException("Jwt:Issuer é obrigatório.");
        }

        if (string.IsNullOrWhiteSpace(_options.Audience))
        {
            throw new InvalidOperationException("Jwt:Audience é obrigatório.");
        }

        _rsa = RSA.Create();
        var pem = _options.SigningKeyPem
            .Replace("\\r\\n", "\n", StringComparison.Ordinal)
            .Replace("\\n", "\n", StringComparison.Ordinal);
        _rsa.ImportFromPem(pem);
        _signingCredentials = new SigningCredentials(
            new RsaSecurityKey(_rsa) { KeyId = _options.KeyId },
            SecurityAlgorithms.RsaSha256);
    }

    public string IssueUsuarioToken(Guid userId, string role)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(role);
        if (!UsuarioRoles.IsValid(role))
        {
            throw new ArgumentException("Role inválida.", nameof(role));
        }

        var claims = new Claim[]
        {
            new(JwtRegisteredClaimNames.Sub, userId.ToString("D")),
            new("role", role)
        };

        var handler = new JwtSecurityTokenHandler();
        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(_options.LifetimeMinutes),
            Issuer = _options.Issuer,
            Audience = _options.Audience,
            SigningCredentials = _signingCredentials
        };

        var token = handler.CreateToken(descriptor);
        return handler.WriteToken(token);
    }

    public object GetJwks()
    {
        var parameters = _rsa.ExportParameters(false);
        var jwk = new JsonWebKey
        {
            Kty = "RSA",
            Use = "sig",
            Kid = _options.KeyId,
            Alg = SecurityAlgorithms.RsaSha256,
            N = Base64UrlEncoder.Encode(parameters.Modulus!),
            E = Base64UrlEncoder.Encode(parameters.Exponent!)
        };

        return new { keys = new[] { jwk } };
    }

    public void Dispose() => _rsa.Dispose();
}
