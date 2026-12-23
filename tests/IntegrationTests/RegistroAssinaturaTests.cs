using System.Net;
using System.Net.Http.Json;
using Application.Abstractions.Clients;
using IntegrationTests.Infrastructure;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace IntegrationTests;

[Collection(nameof(IntegrationFixture))]
public sealed class RegistroAssinaturaTests(CustomWebApplicationFactory factory)
{
    [Fact]
    public async Task Registro_QuandoAssinaturaFalha_Retorna503ERemoveUsuario()
    {
        // Arrange
        await using var failingFactory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IAssinaturaClient>();
                services.AddSingleton<IAssinaturaClient, FailingAssinaturaStub>();
            });
        });
        var client = failingFactory.CreateClient();
        var email = $"falha-{Guid.NewGuid():N}@example.com";

        // Act
        var registro = await client.PostAsJsonAsync(
            "/autenticacao/registro",
            new { email, senha = "senha-teste" });
        var login = await client.PostAsJsonAsync(
            "/autenticacao/login",
            new { email, senha = "senha-teste" });

        // Assert
        Assert.Equal(HttpStatusCode.ServiceUnavailable, registro.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, login.StatusCode);
    }

    [Fact]
    public async Task Registro_QuandoAssinaturaOk_RetornaToken()
    {
        // Arrange
        var client = factory.CreateClient();
        var email = $"ok-{Guid.NewGuid():N}@example.com";

        // Act
        var registro = await client.PostAsJsonAsync(
            "/autenticacao/registro",
            new { email, senha = "senha-teste" });

        // Assert
        Assert.Equal(HttpStatusCode.OK, registro.StatusCode);
    }
}
