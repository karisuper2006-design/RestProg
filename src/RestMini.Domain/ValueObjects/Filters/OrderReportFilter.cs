using System;
using RestMini.Domain.Enums;

namespace RestMini.Domain.ValueObjects.Filters;

public sealed class OrderReportFilter
{
    public DateTimeOffset? From { get; init; }
    public DateTimeOffset? To { get; init; }
    public Guid? ClientId { get; init; }
    public OrderReportGrouping GroupBy { get; init; } = OrderReportGrouping.Client;
}
