using System.Security.Cryptography;

namespace IntegrationTests.Infrastructure;

public static class TestJwt
{
    public static string PrivateKeyPem { get; }

    static TestJwt()
    {
        using var rsa = RSA.Create(2048);
        PrivateKeyPem = rsa.ExportRSAPrivateKeyPem();
    }
}
