namespace RestMini.Application.Common.Exceptions;

public sealed class ConflictException : ServiceException
{
    public ConflictException(string message) : base(message)
    {
    }
}
