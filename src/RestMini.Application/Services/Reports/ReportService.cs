using System.Collections.Generic;
using RestMini.Application.Common.Exceptions;
using RestMini.Application.Common.Validation;
using RestMini.Application.Contracts.Reports;
using RestMini.Domain.Abstractions;
using RestMini.Domain.ValueObjects.Filters;

namespace RestMini.Application.Services.Reports;

public sealed class ReportService : IReportService
{
    private readonly IReportRepository _reportRepository;

    public ReportService(IReportRepository reportRepository)
    {
        _reportRepository = reportRepository;
    }

    public async Task<IReadOnlyCollection<OrderReportRowDto>> GetOrderSummaryAsync(OrderReportRequest request, CancellationToken cancellationToken)
    {
        DataAnnotationValidator.Validate(request);
        ValidateRange(request.From, request.To);

        var filter = new OrderReportFilter
        {
            ClientId = request.ClientId,
            From = request.From,
            To = request.To,
            GroupBy = request.GroupBy
        };

        var rows = await _reportRepository.QueryOrderSummaryAsync(filter, cancellationToken);
        return rows.Select(row => new OrderReportRowDto(
            row.Key,
            row.ClientId,
            row.PeriodStart,
            row.TotalAmount,
            row.OrderCount)).ToArray();
    }

    private static void ValidateRange(DateTimeOffset? from, DateTimeOffset? to)
    {
        if (from.HasValue && to.HasValue && from.Value > to.Value)
        {
            throw new ValidationException(
                "Invalid date range.",
                new Dictionary<string, string[]>
                {
                    ["from"] = new[] { "From must be earlier than To." }
                });
        }
    }
}
