using Api.Contracts.Validation;

namespace Api.Controllers.Business.Login;

public sealed class LoginRequestValidator : IValidator<LoginRequest>
{
    public ValidationResult Validate(LoginRequest request)
    {
        var result = new ValidationResult();

        if (string.IsNullOrWhiteSpace(request.Email))
        {
            result.Errors.Add("E-mail não pode estar vazio.");
        }

        if (string.IsNullOrWhiteSpace(request.Senha))
        {
            result.Errors.Add("Senha não pode estar vazia.");
        }

        return result;
    }
}
