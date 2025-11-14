using Microsoft.Data.SqlClient;
using RestMini.Domain.Abstractions;
using RestMini.Domain.Entities;
using RestMini.Domain.ValueObjects;
using RestMini.Domain.ValueObjects.Filters;
using RestMini.Infrastructure.Data;

namespace RestMini.Infrastructure.Repositories;

public sealed class OrderRepository : IOrderRepository
{
    private const string OrderColumns = "Id, ClientId, Amount, Currency, Status, Description, CreatedAt, UpdatedAt";
    private readonly ISqlConnectionFactory _connectionFactory;

    public OrderRepository(ISqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<PagedResult<Order>> SearchAsync(OrderFilter filter, CancellationToken cancellationToken)
    {
        await using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var where = BuildOrderWhere(filter);
        var commandText = $@"
SELECT {OrderColumns}
FROM Orders o
WHERE {where}
ORDER BY o.CreatedAt DESC
OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;

SELECT COUNT(1)
FROM Orders o
WHERE {where};";

        using var command = new SqlCommand(commandText, connection);
        AddOrderFilterParameters(command, filter);
        command.Parameters.AddWithValue("@Skip", filter.Skip);
        command.Parameters.AddWithValue("@Take", filter.Take);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        var items = new List<Order>();
        while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            items.Add(MapOrder(reader));
        }

        var total = 0;
        if (await reader.NextResultAsync(cancellationToken).ConfigureAwait(false) && await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            total = reader.GetInt32(0);
        }

        return new PagedResult<Order>(items, total, filter.Page, filter.PageSize);
    }

    public async Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        await using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var commandText = $"SELECT {OrderColumns} FROM Orders WHERE Id = @Id";
        using var command = new SqlCommand(commandText, connection);
        command.Parameters.AddWithValue("@Id", id);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        if (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            return MapOrder(reader);
        }

        return null;
    }

    public async Task<Guid> CreateAsync(Order order, CancellationToken cancellationToken)
    {
        await using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var commandText = @"
INSERT INTO Orders (Id, ClientId, Amount, Currency, Status, Description, CreatedAt, UpdatedAt)
VALUES (@Id, @ClientId, @Amount, @Currency, @Status, @Description, @CreatedAt, @UpdatedAt);";

        using var command = new SqlCommand(commandText, connection);
        FillOrderParameters(command, order);
        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        return order.Id;
    }

    public async Task UpdateAsync(Order order, CancellationToken cancellationToken)
    {
        await using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var commandText = @"
UPDATE Orders
SET Amount = @Amount,
    Currency = @Currency,
    Status = @Status,
    Description = @Description,
    CreatedAt = @CreatedAt,
    UpdatedAt = @UpdatedAt
WHERE Id = @Id;";

        using var command = new SqlCommand(commandText, connection);
        FillOrderParameters(command, order);
        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        await using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var commandText = "DELETE FROM Orders WHERE Id = @Id";
        using var command = new SqlCommand(commandText, connection);
        command.Parameters.AddWithValue("@Id", id);
        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private static string BuildOrderWhere(OrderFilter filter)
    {
        var conditions = new List<string> { "1 = 1" };
        if (filter.ClientId.HasValue)
        {
            conditions.Add("o.ClientId = @ClientId");
        }

        if (filter.Status.HasValue)
        {
            conditions.Add("o.Status = @Status");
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

    private static void AddOrderFilterParameters(SqlCommand command, OrderFilter filter)
    {
        if (filter.ClientId.HasValue)
        {
            command.Parameters.AddWithValue("@ClientId", filter.ClientId.Value);
        }

        if (filter.Status.HasValue)
        {
            command.Parameters.AddWithValue("@Status", (int)filter.Status.Value);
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

    private static void FillOrderParameters(SqlCommand command, Order order)
    {
        command.Parameters.AddWithValue("@Id", order.Id);
        command.Parameters.AddWithValue("@ClientId", order.ClientId);
        command.Parameters.AddWithValue("@Amount", order.Amount);
        command.Parameters.AddWithValue("@Currency", order.Currency);
        command.Parameters.AddWithValue("@Status", (int)order.Status);
        command.Parameters.AddWithValue("@Description", (object?)order.Description ?? DBNull.Value);
        command.Parameters.AddWithValue("@CreatedAt", order.CreatedAt);
        command.Parameters.AddWithValue("@UpdatedAt", (object?)order.UpdatedAt ?? DBNull.Value);
    }

    private static Order MapOrder(SqlDataReader reader)
    {
        return new Order
        {
            Id = reader.GetGuid(0),
            ClientId = reader.GetGuid(1),
            Amount = reader.GetDecimal(2),
            Currency = reader.GetString(3),
            Status = (RestMini.Domain.Enums.OrderStatus)reader.GetInt32(4),
            Description = reader.IsDBNull(5) ? null : reader.GetString(5),
            CreatedAt = reader.GetDateTimeOffset(6),
            UpdatedAt = reader.IsDBNull(7) ? null : reader.GetDateTimeOffset(7)
        };
    }
}
