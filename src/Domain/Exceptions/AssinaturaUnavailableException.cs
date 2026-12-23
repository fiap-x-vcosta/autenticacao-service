namespace Domain.Exceptions;

public sealed class AssinaturaUnavailableException : DomainException
{
    public AssinaturaUnavailableException(string message) : base(message)
    {
    }

    public AssinaturaUnavailableException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
