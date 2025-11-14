using Microsoft.Data.SqlClient;

namespace RestMini.Infrastructure.Data;

public interface ISqlConnectionFactory
{
    Task<SqlConnection> CreateOpenConnectionAsync(CancellationToken cancellationToken);
}
