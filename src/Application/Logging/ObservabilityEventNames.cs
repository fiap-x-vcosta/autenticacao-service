namespace Application.Logging;

internal static class ObservabilityEventNames
{
    public const string UsuarioRegistrado = "autenticacao.usuario.registrado";

    public const string UsuarioLoginSucesso = "autenticacao.usuario.login_sucesso";

    public const string UsuarioLoginFalha = "autenticacao.usuario.login_falha";

    public const string UsuarioEmailNaoEncontrado = "autenticacao.usuario.email_nao_encontrado";

    public const string HostFatal = "autenticacao.host.fatal";
}
