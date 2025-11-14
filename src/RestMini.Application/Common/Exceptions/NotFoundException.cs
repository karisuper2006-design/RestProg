namespace RestMini.Application.Common.Exceptions;

public sealed class NotFoundException : ServiceException
{
    public NotFoundException(string message) : base(message)
    {
    }
}
