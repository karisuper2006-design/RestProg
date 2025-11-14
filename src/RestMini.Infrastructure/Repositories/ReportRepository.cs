using Microsoft.Data.SqlClient;
using RestMini.Domain.Abstractions;
using RestMini.Domain.Enums;
using RestMini.Domain.ValueObjects;
using RestMini.Domain.ValueObjects.Filters;
using RestMini.Infrastructure.Data;

namespace RestMini.Infrastructure.Repositories;

public sealed class ReportRepository : IReportRepository
{
    private readonly ISqlConnectionFactory _connectionFactory;

    public ReportRepository(ISqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyCollection<OrderReportRow>> QueryOrderSummaryAsync(OrderReportFilter filter, CancellationToken cancellationToken)
    {
        await using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var grouping = BuildGrouping(filter.GroupBy);
        var where = BuildReportWhere(filter);

        var commandText = $@"
SELECT
    {grouping.KeyExpression} AS GroupKey,
    {grouping.ClientIdExpression} AS ClientId,
    {grouping.PeriodExpression} AS PeriodStart,
    SUM(o.Amount) AS TotalAmount,
    COUNT(1) AS OrderCount
FROM Orders o
WHERE {where}
GROUP BY {grouping.GroupByExpression}
ORDER BY {grouping.OrderByExpression};";

        using var command = new SqlCommand(commandText, connection);
        AddReportParameters(command, filter);

        var rows = new List<OrderReportRow>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            rows.Add(new OrderReportRow
            {
                Key = reader.GetString(0),
                ClientId = reader.IsDBNull(1) ? null : reader.GetGuid(1),
                PeriodStart = reader.IsDBNull(2) ? null : new DateTimeOffset(DateTime.SpecifyKind(reader.GetDateTime(2), DateTimeKind.Utc)),
                TotalAmount = reader.GetDecimal(3),
                OrderCount = reader.GetInt32(4)
            });
        }

        return rows;
    }

    private static (string KeyExpression, string ClientIdExpression, string PeriodExpression, string GroupByExpression, string OrderByExpression) BuildGrouping(OrderReportGrouping grouping)
    {
        return grouping switch
        {
            OrderReportGrouping.Day => (
                "CONVERT(nvarchar(10), CONVERT(date, o.CreatedAt), 23)",
                "NULL",
                "CONVERT(date, o.CreatedAt)",
                "CONVERT(date, o.CreatedAt)",
                "CONVERT(date, o.CreatedAt)"
            ),
            OrderReportGrouping.Month => (
                "FORMAT(o.CreatedAt, 'yyyy-MM')",
                "NULL",
                "DATEFROMPARTS(YEAR(o.CreatedAt), MONTH(o.CreatedAt), 1)",
                "DATEFROMPARTS(YEAR(o.CreatedAt), MONTH(o.CreatedAt), 1)",
                "DATEFROMPARTS(YEAR(o.CreatedAt), MONTH(o.CreatedAt), 1)"
            ),
            _ => (
                "CONVERT(nvarchar(36), o.ClientId)",
                "o.ClientId",
                "NULL",
                "o.ClientId",
                "o.ClientId"
            )
        };
    }

    private static string BuildReportWhere(OrderReportFilter filter)
    {
        var conditions = new List<string> { "1 = 1" };
        if (filter.ClientId.HasValue)
        {
            conditions.Add("o.ClientId = @ClientId");
        }

        if (filter.From.HasValue)
        {
            conditions.Add("o.CreatedAt >= @From");
        }

        if (filter.To.HasValue)
        {
            conditions.Add("o.CreatedAt <= @To");
        }

        return string.Join(" AND ", conditions);
    }

    private static void AddReportParameters(SqlCommand command, OrderReportFilter filter)
    {
        if (filter.ClientId.HasValue)
        {
            command.Parameters.AddWithValue("@ClientId", filter.ClientId.Value);
        }

        if (filter.From.HasValue)
        {
            command.Parameters.AddWithValue("@From", filter.From.Value);
        }

        if (filter.To.HasValue)
        {
            command.Parameters.AddWithValue("@To", filter.To.Value);
        }
    }
}
