using Api.ViewModels;
using Application.UseCases.Usuario.Responses;

namespace Api.Presenters;

public sealed class TokenPresenter
{
    public TokenViewModel Present(TokenResponse response) => new() { Token = response.Token };
}
