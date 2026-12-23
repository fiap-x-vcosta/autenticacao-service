using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using BuildingBlocks.Http.Auth;
using IntegrationTests.Infrastructure;

namespace IntegrationTests;

[Collection(nameof(IntegrationFixture))]
public sealed class AuthFlowTests(CustomWebApplicationFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Registro_Login_Jwks_EEmailSystemApi()
    {
        // Arrange
        var email = $"user-{Guid.NewGuid():N}@example.com";
        const string senha = "senha-teste";

        // Act — registro
        var registro = await _client.PostAsJsonAsync(
            "/autenticacao/registro",
            new { email, senha });

        // Assert
        Assert.Equal(HttpStatusCode.OK, registro.StatusCode);
        var registroBody = await registro.Content.ReadFromJsonAsync<JsonElement>();
        var token = registroBody.GetProperty("token").GetString();
        Assert.False(string.IsNullOrWhiteSpace(token));

        // Act — login
        var login = await _client.PostAsJsonAsync(
            "/autenticacao/login",
            new { email, senha });
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);

        // Act — jwks
        var jwks = await _client.GetAsync("/autenticacao/.well-known/jwks.json");
        Assert.Equal(HttpStatusCode.OK, jwks.StatusCode);
        var jwksBody = await jwks.Content.ReadAsStringAsync();
        Assert.Contains("keys", jwksBody, StringComparison.Ordinal);

        // Act — health
        var health = await _client.GetAsync("/autenticacao/health");
        Assert.Equal(HttpStatusCode.OK, health.StatusCode);

        // Derive userId from JWT payload (sub)
        var payload = token.Split('.')[1];
        var padded = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=')
            .Replace('-', '+')
            .Replace('_', '/');
        var json = JsonDocument.Parse(Convert.FromBase64String(padded));
        var userId = json.RootElement.GetProperty("sub").GetString();
        Assert.False(string.IsNullOrWhiteSpace(userId));
        Assert.Equal("user", json.RootElement.GetProperty("role").GetString());

        var loginBody = await login.Content.ReadFromJsonAsync<JsonElement>();
        var loginToken = loginBody.GetProperty("token").GetString();
        Assert.False(string.IsNullOrWhiteSpace(loginToken));
        var loginPayload = loginToken.Split('.')[1];
        var loginPadded = loginPayload.PadRight(loginPayload.Length + (4 - loginPayload.Length % 4) % 4, '=')
            .Replace('-', '+')
            .Replace('_', '/');
        var loginJson = JsonDocument.Parse(Convert.FromBase64String(loginPadded));
        Assert.Equal("user", loginJson.RootElement.GetProperty("role").GetString());

        // Act — system email sem chave
        var semChave = await _client.GetAsync($"/system/autenticacao/usuarios/{userId}/email");
        Assert.Equal(HttpStatusCode.Unauthorized, semChave.StatusCode);

        // Act — system email com chave
        using var comChaveRequest = new HttpRequestMessage(
            HttpMethod.Get,
            $"/system/autenticacao/usuarios/{userId}/email");
        comChaveRequest.Headers.Add(ServiceKeyAuthorizeAttribute.HeaderName, CustomWebApplicationFactory.ServiceAuthKey);
        var comChave = await _client.SendAsync(comChaveRequest);
        Assert.Equal(HttpStatusCode.OK, comChave.StatusCode);
        var emailBody = await comChave.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(email, emailBody.GetProperty("email").GetString());
    }

    [Fact]
    public async Task RegistroDuplicado_RetornaConflict()
    {
        // Arrange
        var email = $"dup-{Guid.NewGuid():N}@example.com";
        var payload = new { email, senha = "senha" };

        // Act
        var first = await _client.PostAsJsonAsync("/autenticacao/registro", payload);
        var second = await _client.PostAsJsonAsync("/autenticacao/registro", payload);

        // Assert
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    [Fact]
    public async Task LoginInvalido_RetornaUnauthorized()
    {
        // Arrange / Act
        var response = await _client.PostAsJsonAsync(
            "/autenticacao/login",
            new { email = "naoexiste@example.com", senha = "x" });

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
