using System;

namespace RestMini.Domain.ValueObjects;

public sealed class OrderReportRow
{
    public string Key { get; init; } = string.Empty;
    public Guid? ClientId { get; init; }
    public DateTimeOffset? PeriodStart { get; init; }
    public decimal TotalAmount { get; init; }
    public int OrderCount { get; init; }
}
