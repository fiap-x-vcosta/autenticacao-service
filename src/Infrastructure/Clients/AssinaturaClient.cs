using System.Net.Http.Json;
using Application.Abstractions.Clients;
using Domain.Exceptions;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Clients;

public sealed class AssinaturaClient(HttpClient httpClient, IConfiguration configuration) : IAssinaturaClient
{
    public async Task CriarNoMinimoAsync(Guid userId, CancellationToken cancellationToken)
    {
        try
        {
            using var request = ServiceRequest.Create(
                HttpMethod.Post,
                "/system/assinatura/assinaturas",
                configuration["ServiceAuth:Key"]);
            request.Content = JsonContent.Create(new { userId });

            using var response = await httpClient.SendAsync(request, cancellationToken);
            if (response.IsSuccessStatusCode)
            {
                return;
            }

            throw new AssinaturaUnavailableException(
                $"Assinatura HTTP {(int)response.StatusCode} ao criar assinatura do usuário {userId:D}.");
        }
        catch (AssinaturaUnavailableException)
        {
            throw;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new AssinaturaUnavailableException(
                $"Assinatura indisponível ao criar assinatura do usuário {userId:D}.",
                ex);
        }
    }
}
