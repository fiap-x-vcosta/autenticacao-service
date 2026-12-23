using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using BuildingBlocks.Http.Auth;
using IntegrationTests.Infrastructure;
using Microsoft.Extensions.Configuration;

namespace IntegrationTests;

[Collection(nameof(IntegrationFixture))]
public sealed class SeedAndListagemTests(CustomWebApplicationFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Listagem_SemChave_RetornaUnauthorized()
    {
        // Arrange / Act
        var response = await _client.GetAsync("/system/autenticacao/usuarios");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Listagem_ComChave_RetornaUsuarioRegistrado()
    {
        // Arrange
        var email = $"lista-{Guid.NewGuid():N}@example.com";
        var registro = await _client.PostAsJsonAsync(
            "/autenticacao/registro",
            new { email, senha = "senha-teste" });
        Assert.Equal(HttpStatusCode.OK, registro.StatusCode);

        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"/system/autenticacao/usuarios?limit=50&email={Uri.EscapeDataString(email)}");
        request.Headers.Add(ServiceKeyAuthorizeAttribute.HeaderName, CustomWebApplicationFactory.ServiceAuthKey);

        // Act
        var response = await _client.SendAsync(request);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(1, body.GetProperty("totalCount").GetInt32());
        var item = body.GetProperty("items")[0];
        Assert.Equal(email, item.GetProperty("email").GetString());
        Assert.Equal("user", item.GetProperty("role").GetString());
        Assert.True(item.TryGetProperty("userId", out _));
        Assert.True(item.TryGetProperty("criadoEm", out _));
        Assert.Equal(50, body.GetProperty("limit").GetInt32());
        Assert.True(body.TryGetProperty("nextCursor", out _));
        Assert.True(body.TryGetProperty("prevCursor", out _));
        Assert.True(body.TryGetProperty("totalPages", out _));
    }

    [Fact]
    public async Task Listagem_LimitInvalido_RetornaBadRequest()
    {
        // Arrange
        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            "/system/autenticacao/usuarios?limit=0");
        request.Headers.Add(ServiceKeyAuthorizeAttribute.HeaderName, CustomWebApplicationFactory.ServiceAuthKey);

        // Act
        var response = await _client.SendAsync(request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task SeedAdmin_Login_EmiteRoleAdmin()
    {
        // Arrange
        await using var seededFactory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureAppConfiguration((_, config) =>
            {
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["SeedAdmin:Email"] = "admin@teste.com",
                    ["SeedAdmin:Senha"] = "senha-admin-teste"
                });
            });
        });
        var client = seededFactory.CreateClient();

        // Act
        var login = await client.PostAsJsonAsync(
            "/autenticacao/login",
            new { email = "admin@teste.com", senha = "senha-admin-teste" });

        // Assert
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        var body = await login.Content.ReadFromJsonAsync<JsonElement>();
        var token = body.GetProperty("token").GetString()
            ?? throw new InvalidOperationException("Login sem token.");
        Assert.False(string.IsNullOrWhiteSpace(token));
        Assert.Equal("admin", ReadRole(token));
    }

    private static string ReadRole(string token)
    {
        var payload = token.Split('.')[1];
        var padded = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=')
            .Replace('-', '+')
            .Replace('_', '/');
        var json = JsonDocument.Parse(Convert.FromBase64String(padded));
        return json.RootElement.GetProperty("role").GetString()
            ?? throw new InvalidOperationException("JWT sem claim role.");
    }
}
