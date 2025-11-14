using System.ComponentModel.DataAnnotations;

namespace RestMini.Application.Contracts.Clients;

public sealed class ClientQuery
{
    [StringLength(150)]
    public string? Search { get; init; }

    public bool? IsActive { get; init; }

    [Range(1, 1000)]
    public int Page { get; init; } = 1;

    [Range(1, 200)]
    public int PageSize { get; init; } = 20;

    [RegularExpression("^(name|email|createdAt)$", ErrorMessage = "SortBy must be name, email or createdAt.")]
    public string SortBy { get; init; } = "name";

    public bool Desc { get; init; }
}
