namespace RestMini.Application.Options;

public sealed class ApiKeyOptions
{
    public const string SectionName = "ApiKey";

    public string HeaderName { get; set; } = "X-Api-Key";
    public string[] Keys { get; set; } = Array.Empty<string>();
}
