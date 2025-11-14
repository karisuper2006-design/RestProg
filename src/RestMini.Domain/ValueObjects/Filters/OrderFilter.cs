using System;
using RestMini.Domain.Enums;

namespace RestMini.Domain.ValueObjects.Filters;

public sealed class OrderFilter
{
    public Guid? ClientId { get; init; }
    public OrderStatus? Status { get; init; }
    public DateTimeOffset? From { get; init; }
    public DateTimeOffset? To { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;

    public int Skip => Math.Max(Page - 1, 0) * PageSize;
    public int Take => Math.Clamp(PageSize, 1, 200);
}
