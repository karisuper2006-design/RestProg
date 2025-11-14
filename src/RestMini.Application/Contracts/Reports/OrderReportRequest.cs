using System.ComponentModel.DataAnnotations;
using RestMini.Domain.Enums;

namespace RestMini.Application.Contracts.Reports;

public sealed class OrderReportRequest
{
    public Guid? ClientId { get; init; }

    public DateTimeOffset? From { get; init; }

    public DateTimeOffset? To { get; init; }

    [EnumDataType(typeof(OrderReportGrouping))]
    public OrderReportGrouping GroupBy { get; init; } = OrderReportGrouping.Client;
}
