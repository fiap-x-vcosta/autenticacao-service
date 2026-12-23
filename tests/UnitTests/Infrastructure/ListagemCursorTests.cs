using Infrastructure.Database;

namespace UnitTests.Infrastructure;

public sealed class ListagemCursorTests
{
    [Theory]
    [InlineData(true, false)]
    [InlineData(false, false)]
    [InlineData(true, true)]
    [InlineData(false, true)]
    public void EncodeDecode_RoundTrip(bool towardNext, bool ascending)
    {
        // Arrange
        var criadoEm = new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc);
        var id = Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee");

        // Act
        var encoded = ListagemCursor.Encode(criadoEm, id, towardNext, ascending);
        var decoded = ListagemCursor.TryDecode(encoded, out var decodedEm, out var decodedId, out var dir, out var asc);

        // Assert
        Assert.True(decoded);
        Assert.Equal(criadoEm, decodedEm);
        Assert.Equal(id, decodedId);
        Assert.Equal(towardNext, dir);
        Assert.Equal(ascending, asc);
    }

    [Theory]
    [InlineData("")]
    [InlineData("%%%")]
    [InlineData("not-base64")]
    [InlineData("YQ")]
    public void TryDecode_Invalido_RetornaFalse(string cursor)
    {
        // Arrange / Act
        var decoded = ListagemCursor.TryDecode(cursor, out _, out _, out _, out _);

        // Assert
        Assert.False(decoded);
    }

    [Fact]
    public void TryDecode_DirecaoInvalida_RetornaFalse()
    {
        // Arrange
        var criadoEm = new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc);
        var id = Guid.NewGuid();
        var payload = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes($"{criadoEm.Ticks:D}|{id:N}|x|d"))
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');

        // Act
        var decoded = ListagemCursor.TryDecode(payload, out _, out _, out _, out _);

        // Assert
        Assert.False(decoded);
    }

    [Fact]
    public void TryDecode_SortInvalido_RetornaFalse()
    {
        // Arrange
        var criadoEm = new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc);
        var id = Guid.NewGuid();
        var payload = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes($"{criadoEm.Ticks:D}|{id:N}|n|x"))
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');

        // Act
        var decoded = ListagemCursor.TryDecode(payload, out _, out _, out _, out _);

        // Assert
        Assert.False(decoded);
    }
}
