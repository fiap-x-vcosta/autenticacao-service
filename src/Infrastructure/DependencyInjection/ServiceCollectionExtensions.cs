using Application.Abstractions.Clients;
using Application.Abstractions.Gateways;
using Application.Abstractions.Services;
using BuildingBlocks.Http.Correlation;
using Infrastructure.Clients;
using Infrastructure.Database;
using Infrastructure.Database.Gateways;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<JwtIssuerOptions>(configuration.GetSection(JwtIssuerOptions.SectionName));
        services.Configure<SeedAdminOptions>(configuration.GetSection(SeedAdminOptions.SectionName));
        services.Configure<AssinaturaOptions>(configuration.GetSection(AssinaturaOptions.SectionName));

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IUsuarioGateway, UsuarioGateway>();
        services.AddSingleton<IPasswordHasher, AspNetPasswordHasher>();
        services.AddSingleton<IJwtIssuer, JwtIssuer>();
        services.AddScoped<IAdminSeeder, AdminSeeder>();

        var assinatura = configuration.GetSection(AssinaturaOptions.SectionName).Get<AssinaturaOptions>()
            ?? new AssinaturaOptions();
        var timeoutSeconds = assinatura.TimeoutSeconds <= 0
            ? AssinaturaOptions.DefaultTimeoutSeconds
            : assinatura.TimeoutSeconds;

        services.AddHttpClient<IAssinaturaClient, AssinaturaClient>(client =>
            {
                ConfigureBaseAddress(client, assinatura.BaseUrl);
                client.Timeout = TimeSpan.FromSeconds(timeoutSeconds);
            })
            .AddCorrelationIdPropagation();

        return services;
    }

    private static void ConfigureBaseAddress(HttpClient client, string? baseUrl)
    {
        if (!string.IsNullOrWhiteSpace(baseUrl))
        {
            client.BaseAddress = new Uri(baseUrl);
        }
    }
}
