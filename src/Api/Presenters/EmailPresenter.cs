using Api.ViewModels;

namespace Api.Presenters;

public sealed class EmailPresenter
{
    public EmailViewModel Present(string email) => new() { Email = email };
}
