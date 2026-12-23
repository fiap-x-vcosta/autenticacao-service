namespace Application.Abstractions.Services;

public interface IJwtIssuer
{
    string IssueUsuarioToken(Guid userId, string role);

    object GetJwks();
}
