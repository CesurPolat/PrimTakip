namespace PrimTakip.Application.Exceptions;

public sealed class ConcurrentWriteException(string message, Exception innerException) : Exception(message, innerException)
{
}
