namespace Domain.Entities;

public static class UsuarioRoles
{
    public const string User = "user";

    public const string Admin = "admin";

    public static bool IsValid(string role) =>
        role is User or Admin;
}
