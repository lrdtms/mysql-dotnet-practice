using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;

namespace mysql_dotnet_practice.Database;

public sealed class DatabaseConnection
{
    private readonly string _connectionString;
    private readonly int _retryAttempts;
    private readonly int _retryDelayMs;

    public DatabaseConnection(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("MySql")
            ?? throw new InvalidOperationException("Connection string 'MySql' is missing.");

        string? retryAttempts = configuration["Connection:RetryAttempts"];
        string? retryDelayMs = configuration["Connection:RetryDelayMs"];

        _retryAttempts = int.TryParse(retryAttempts, out int parsedRetryAttempts) ? parsedRetryAttempts : 8;
        _retryDelayMs = int.TryParse(retryDelayMs, out int parsedRetryDelayMs) ? parsedRetryDelayMs : 1500;
    }

    public async Task<MySqlConnection> OpenAsync(CancellationToken cancellationToken = default)
    {
        Exception? lastException = null;

        for (int attempt = 1; attempt <= _retryAttempts; attempt++)
        {
            try
            {
                MySqlConnection connection = new(_connectionString);
                await connection.OpenAsync(cancellationToken);
                return connection;
            }
            catch (Exception ex)
            {
                lastException = ex;

                if (attempt == _retryAttempts)
                {
                    break;
                }

                await Task.Delay(_retryDelayMs, cancellationToken);
            }
        }

        throw new InvalidOperationException(
            $"Failed to connect to MySQL after {_retryAttempts} attempts.",
            lastException);
    }
}
