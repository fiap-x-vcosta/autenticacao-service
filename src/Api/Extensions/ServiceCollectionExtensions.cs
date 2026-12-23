using System.Text.Json.Serialization;
using Api.Contracts.Validation;
using Api.Controllers.Business.Login;
using Api.Controllers.Business.Registro;
using Api.Presenters;
using BuildingBlocks.Http.ProblemDetails;
using Domain.Exceptions;
using Infrastructure.DependencyInjection;

namespace Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddApiServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddInfrastructure(configuration);

        services.AddScoped<TokenPresenter>();
        services.AddScoped<EmailPresenter>();
        services.AddScoped<UsuarioListPresenter>();
        services.AddSingleton<IValidator<RegistroRequest>, RegistroRequestValidator>();
        services.AddSingleton<IValidator<LoginRequest>, LoginRequestValidator>();

        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(
                typeof(Application.UseCases.Usuario.Commands.Login.LoginCommand).Assembly));

        services.AddBuildingBlocksProblemDetails(options =>
        {
            options.Map<DomainNotFoundException>(StatusCodes.Status404NotFound, "Not Found");
            options.Map<KeyNotFoundException>(StatusCodes.Status404NotFound, "Not Found");
            options.Map<BusinessRuleException>(StatusCodes.Status409Conflict, "Conflict");
            options.Map<ArgumentException>(StatusCodes.Status400BadRequest, "Bad Request");
            options.Map<UnauthorizedAccessException>(StatusCodes.Status401Unauthorized, "Unauthorized");
            options.Map<AssinaturaUnavailableException>(
                StatusCodes.Status503ServiceUnavailable,
                "Service Unavailable");
        });

        services.AddControllers(options =>
            {
                options.Filters.AddService<ProblemDetailsExceptionFilter>();
            })
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });

        services.AddAuthorization();
    }
}
