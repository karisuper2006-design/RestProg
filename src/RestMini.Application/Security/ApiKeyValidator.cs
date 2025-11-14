using System;
using System.Linq;
using Microsoft.Extensions.Options;
using RestMini.Application.Options;

namespace RestMini.Application.Security;

public sealed class ApiKeyValidator : IApiKeyValidator
{
    private readonly ApiKeyOptions _options;

    public ApiKeyValidator(IOptions<ApiKeyOptions> options)
    {
        _options = options.Value;
    }

    public bool IsValid(string? apiKey)
    {
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            return false;
        }

        return _options.Keys.Any(key => string.Equals(key, apiKey, StringComparison.Ordinal));
    }
}
