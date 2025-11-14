namespace RestMini.Application.Security;

public interface IApiKeyValidator
{
    bool IsValid(string? apiKey);
}
