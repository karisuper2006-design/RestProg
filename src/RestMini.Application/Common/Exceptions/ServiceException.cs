using System;

namespace RestMini.Application.Common.Exceptions;

public abstract class ServiceException : Exception
{
    protected ServiceException(string message) : base(message)
    {
    }
}
