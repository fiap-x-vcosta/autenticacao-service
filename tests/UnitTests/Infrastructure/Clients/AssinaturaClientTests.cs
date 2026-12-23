using System.Net;
using System.Text.Json;
using BuildingBlocks.Http.Auth;
using Domain.Exceptions;
using Infrastructure.Clients;
using Microsoft.Extensions.Configuration;

namespace UnitTests.Infrastructure.Clients;

public sealed class AssinaturaClientTests
{
    [Theory]
    [InlineData(HttpStatusCode.Created)]
    [InlineData(HttpStatusCode.OK)]
    public async Task CriarNoMinimo_QuandoSucesso_NaoLanca(HttpStatusCode statusCode)
    {
        // Arrange
        var handler = new StubHandler(_ => new HttpResponseMessage(statusCode));
        var client = CreateClient(handler);
        var userId = Guid.NewGuid();

        // Act
        await client.CriarNoMinimoAsync(userId, CancellationToken.None);

        // Assert
        Assert.NotNull(handler.LastRequest);
        Assert.Equal(HttpMethod.Post, handler.LastRequest!.Method);
        Assert.Equal("/system/assinatura/assinaturas", handler.LastRequest.RequestUri!.PathAndQuery);
        Assert.True(handler.LastRequest.Headers.TryGetValues(ServiceKeyAuthorizeAttribute.HeaderName, out var keys));
        Assert.Equal("service-key", Assert.Single(keys));
        var json = await handler.LastRequest.Content!.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);
        Assert.Equal(userId, doc.RootElement.GetProperty("userId").GetGuid());
    }

    [Fact]
    public async Task CriarNoMinimo_QuandoHttpFalha_Lanca()
    {
        // Arrange
        var handler = new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.InternalServerError));
        var client = CreateClient(handler);

        // Act / Assert
        await Assert.ThrowsAsync<AssinaturaUnavailableException>(() =>
            client.CriarNoMinimoAsync(Guid.NewGuid(), CancellationToken.None));
    }

    [Fact]
    public async Task CriarNoMinimo_QuandoTransporteFalha_Lanca()
    {
        // Arrange
        var handler = new StubHandler(_ => throw new HttpRequestException("down"));
        var client = CreateClient(handler);

        // Act / Assert
        var ex = await Assert.ThrowsAsync<AssinaturaUnavailableException>(() =>
            client.CriarNoMinimoAsync(Guid.NewGuid(), CancellationToken.None));
        Assert.IsType<HttpRequestException>(ex.InnerException);
    }

    [Fact]
    public async Task CriarNoMinimo_QuandoCanceladoPeloCaller_Propaga()
    {
        // Arrange
        var handler = new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.OK));
        var client = CreateClient(handler);
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        // Act / Assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            client.CriarNoMinimoAsync(Guid.NewGuid(), cts.Token));
    }

    [Fact]
    public async Task CriarNoMinimo_SemServiceKey_NaoEnviaHeader()
    {
        // Arrange
        var handler = new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.Created));
        var http = new HttpClient(handler) { BaseAddress = new Uri("http://assinatura.test") };
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>())
            .Build();
        var client = new AssinaturaClient(http, configuration);

        // Act
        await client.CriarNoMinimoAsync(Guid.NewGuid(), CancellationToken.None);

        // Assert
        Assert.False(handler.LastRequest!.Headers.Contains(ServiceKeyAuthorizeAttribute.HeaderName));
    }

    private static AssinaturaClient CreateClient(StubHandler handler)
    {
        var http = new HttpClient(handler) { BaseAddress = new Uri("http://assinatura.test") };
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ServiceAuth:Key"] = "service-key"
            })
            .Build();
        return new AssinaturaClient(http, configuration);
    }

    private sealed class StubHandler(Func<HttpRequestMessage, HttpResponseMessage> responder) : HttpMessageHandler
    {
        public HttpRequestMessage? LastRequest { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            LastRequest = await CloneAsync(request, cancellationToken);
            return responder(request);
        }

        private static async Task<HttpRequestMessage> CloneAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            var clone = new HttpRequestMessage(request.Method, request.RequestUri);
            foreach (var header in request.Headers)
            {
                clone.Headers.TryAddWithoutValidation(header.Key, header.Value);
            }

            if (request.Content is not null)
            {
                var bytes = await request.Content.ReadAsByteArrayAsync(cancellationToken);
                clone.Content = new ByteArrayContent(bytes);
                foreach (var header in request.Content.Headers)
                {
                    clone.Content.Headers.TryAddWithoutValidation(header.Key, header.Value);
                }
            }

            return clone;
        }
    }
}
