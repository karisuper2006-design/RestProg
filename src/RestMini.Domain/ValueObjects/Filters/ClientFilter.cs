using System;

namespace RestMini.Domain.ValueObjects.Filters;

public sealed class ClientFilter
{
    public string? Search { get; init; }
    public bool? IsActive { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
    public string SortBy { get; init; } = "name";
    public bool SortDescending { get; init; }

    public int Skip => Math.Max(Page - 1, 0) * PageSize;
    public int Take => Math.Clamp(PageSize, 1, 200);
}
