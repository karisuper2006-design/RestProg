using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using RestMini.Domain.ValueObjects;
using RestMini.Domain.ValueObjects.Filters;

namespace RestMini.Domain.Abstractions;

public interface IReportRepository
{
    Task<IReadOnlyCollection<OrderReportRow>> QueryOrderSummaryAsync(OrderReportFilter filter, CancellationToken cancellationToken);
}
