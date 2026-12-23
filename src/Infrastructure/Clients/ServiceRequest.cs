using BuildingBlocks.Http.Auth;

namespace Infrastructure.Clients;

internal static class ServiceRequest
{
    public static HttpRequestMessage Create(HttpMethod method, string path, string? serviceKey)
    {
        var request = new HttpRequestMessage(method, path);
        if (!string.IsNullOrWhiteSpace(serviceKey))
        {
            request.Headers.TryAddWithoutValidation(ServiceKeyAuthorizeAttribute.HeaderName, serviceKey);
        }

        return request;
    }
}
