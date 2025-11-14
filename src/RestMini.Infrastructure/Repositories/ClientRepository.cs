using Microsoft.Data.SqlClient;
using System.Globalization;
using Microsoft.Extensions.Logging;
using RestMini.Domain.Abstractions;
using RestMini.Domain.Entities;
using RestMini.Domain.ValueObjects;
using RestMini.Domain.ValueObjects.Filters;
using RestMini.Infrastructure.Data;

namespace RestMini.Infrastructure.Repositories;

public sealed class ClientRepository : IClientRepository
{
    private const string ClientColumns = "Id, Name, Email, Phone, Notes, IsActive, CreatedAt, UpdatedAt";
    private readonly ISqlConnectionFactory _connectionFactory;
    private readonly ILogger<ClientRepository> _logger;

    public ClientRepository(ISqlConnectionFactory connectionFactory, ILogger<ClientRepository> logger)
    {
        _connectionFactory = connectionFactory;
        _logger = logger;
    }

    public async Task<PagedResult<Client>> SearchAsync(ClientFilter filter, CancellationToken cancellationToken)
    {
        await using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var orderBy = GetClientOrderBy(filter);
        var whereClause = BuildClientWhere(filter);

        var commandText = $@"
SELECT {ClientColumns}
FROM Clients c
WHERE {whereClause}
ORDER BY {orderBy}
OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;

SELECT COUNT(1)
FROM Clients c
WHERE {whereClause};";

        using var command = new SqlCommand(commandText, connection);
        AddClientFilterParameters(command, filter);
        command.Parameters.AddWithValue("@Skip", filter.Skip);
        command.Parameters.AddWithValue("@Take", filter.Take);

        var items = new List<Client>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            items.Add(MapClient(reader));
        }

        int total = 0;
        if (await reader.NextResultAsync(cancellationToken).ConfigureAwait(false) && await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            total = reader.GetInt32(0);
        }

        return new PagedResult<Client>(items, total, filter.Page, filter.PageSize);
    }

    public async Task<Client?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        await using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var commandText = $"SELECT {ClientColumns} FROM Clients WHERE Id = @Id";
        using var command = new SqlCommand(commandText, connection);
        command.Parameters.AddWithValue("@Id", id);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        if (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            return MapClient(reader);
        }

        return null;
    }

    public async Task<Guid> CreateAsync(Client client, CancellationToken cancellationToken)
    {
        await using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var commandText = @"
INSERT INTO Clients (Id, Name, Email, Phone, Notes, IsActive, CreatedAt, UpdatedAt)
VALUES (@Id, @Name, @Email, @Phone, @Notes, @IsActive, @CreatedAt, @UpdatedAt);";

        using var command = new SqlCommand(commandText, connection);
        FillClientParameters(command, client);
        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        _logger.LogInformation("Client {ClientId} created", client.Id);
        return client.Id;
    }

    public async Task UpdateAsync(Client client, CancellationToken cancellationToken)
    {
        await using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var commandText = @"
UPDATE Clients
SET Name = @Name,
    Email = @Email,
    Phone = @Phone,
    Notes = @Notes,
    IsActive = @IsActive,
    CreatedAt = @CreatedAt,
    UpdatedAt = @UpdatedAt
WHERE Id = @Id;";

        using var command = new SqlCommand(commandText, connection);
        FillClientParameters(command, client);
        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        await using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var commandText = "DELETE FROM Clients WHERE Id = @Id";
        using var command = new SqlCommand(commandText, connection);
        command.Parameters.AddWithValue("@Id", id);
        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task<bool> HasOrdersAsync(Guid id, CancellationToken cancellationToken)
    {
        await using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var commandText = "SELECT CASE WHEN EXISTS (SELECT 1 FROM Orders WHERE ClientId = @Id) THEN 1 ELSE 0 END";
        using var command = new SqlCommand(commandText, connection);
        command.Parameters.AddWithValue("@Id", id);
        var scalar = await command.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
        return Convert.ToInt32(scalar, CultureInfo.InvariantCulture) == 1;
    }

    public async Task<bool> EmailExistsAsync(string email, Guid? excludingId, CancellationToken cancellationToken)
    {
        await using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var commandText = "SELECT COUNT(1) FROM Clients WHERE Email = @Email" + (excludingId.HasValue ? " AND Id <> @ExcludingId" : string.Empty);
        using var command = new SqlCommand(commandText, connection);
        command.Parameters.AddWithValue("@Email", email);
        if (excludingId.HasValue)
        {
            command.Parameters.AddWithValue("@ExcludingId", excludingId.Value);
        }

        var scalar = await command.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
        return Convert.ToInt32(scalar, CultureInfo.InvariantCulture) > 0;
    }

    private static string BuildClientWhere(ClientFilter filter)
    {
        var conditions = new List<string> { "1 = 1" };
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            conditions.Add("(c.Name LIKE @Search OR c.Email LIKE @Search)");
        }

        if (filter.IsActive.HasValue)
        {
            conditions.Add("c.IsActive = @IsActive");
        }

        return string.Join(" AND ", conditions);
    }

    private static string GetClientOrderBy(ClientFilter filter)
    {
        var column = filter.SortBy?.ToLowerInvariant() switch
        {
            "email" => "c.Email",
            "createdat" => "c.CreatedAt",
            _ => "c.Name"
        };

        var direction = filter.SortDescending ? "DESC" : "ASC";
        return $"{column} {direction}";
    }

    private static void AddClientFilterParameters(SqlCommand command, ClientFilter filter)
    {
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            command.Parameters.AddWithValue("@Search", $"%{filter.Search.Trim()}%");
        }
        else
        {
            command.Parameters.AddWithValue("@Search", DBNull.Value);
        }

        if (filter.IsActive.HasValue)
        {
            command.Parameters.AddWithValue("@IsActive", filter.IsActive.Value);
        }
        else
        {
            command.Parameters.AddWithValue("@IsActive", DBNull.Value);
        }
    }

    private static void FillClientParameters(SqlCommand command, Client client)
    {
        command.Parameters.AddWithValue("@Id", client.Id);
        command.Parameters.AddWithValue("@Name", client.Name);
        command.Parameters.AddWithValue("@Email", client.Email);
        command.Parameters.AddWithValue("@Phone", (object?)client.Phone ?? DBNull.Value);
        command.Parameters.AddWithValue("@Notes", (object?)client.Notes ?? DBNull.Value);
        command.Parameters.AddWithValue("@IsActive", client.IsActive);
        command.Parameters.AddWithValue("@CreatedAt", client.CreatedAt);
        command.Parameters.AddWithValue("@UpdatedAt", (object?)client.UpdatedAt ?? DBNull.Value);
    }

    private static Client MapClient(SqlDataReader reader)
    {
        return new Client
        {
            Id = reader.GetGuid(0),
            Name = reader.GetString(1),
            Email = reader.GetString(2),
            Phone = reader.IsDBNull(3) ? null : reader.GetString(3),
            Notes = reader.IsDBNull(4) ? null : reader.GetString(4),
            IsActive = reader.GetBoolean(5),
            CreatedAt = reader.GetDateTimeOffset(6),
            UpdatedAt = reader.IsDBNull(7) ? null : reader.GetDateTimeOffset(7)
        };
    }
}

