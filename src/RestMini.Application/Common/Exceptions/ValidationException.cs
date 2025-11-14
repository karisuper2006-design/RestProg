using System.Collections.Generic;

namespace RestMini.Application.Common.Exceptions;

public sealed class ValidationException : ServiceException
{
    public ValidationException(string message, IDictionary<string, string[]> errors)
        : base(message)
    {
        Errors = errors;
    }

    public IDictionary<string, string[]> Errors { get; }
}
