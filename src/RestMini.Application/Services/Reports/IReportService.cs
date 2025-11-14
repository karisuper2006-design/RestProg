using RestMini.Application.Contracts.Reports;

namespace RestMini.Application.Services.Reports;

public interface IReportService
{
    Task<IReadOnlyCollection<OrderReportRowDto>> GetOrderSummaryAsync(OrderReportRequest request, CancellationToken cancellationToken);
}
