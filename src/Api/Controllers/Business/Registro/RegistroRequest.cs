namespace Api.Controllers.Business.Registro;

public sealed class RegistroRequest
{
    public string Email { get; init; } = string.Empty;

    public string Senha { get; init; } = string.Empty;
}
