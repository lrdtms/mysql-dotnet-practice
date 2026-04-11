using MySql.Data.MySqlClient;
using mysql_dotnet_practice.Authentication;
using mysql_dotnet_practice.Models;

namespace mysql_dotnet_practice.Database;

public sealed class UserRepository
{
    private readonly DatabaseConnection _databaseConnection;
    private readonly IPasswordValidator _passwordValidator;

    public UserRepository(DatabaseConnection databaseConnection, IPasswordValidator passwordValidator)
    {
        _databaseConnection = databaseConnection;
        _passwordValidator = passwordValidator;
    }

    public async Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        await using MySqlConnection connection = await _databaseConnection.OpenAsync(cancellationToken);
        await using MySqlCommand command = connection.CreateCommand();
        command.CommandText = @"
SELECT id, username, password, created_at
FROM users
WHERE username = @username
LIMIT 1;";
        command.Parameters.AddWithValue("@username", username);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        int idOrdinal = reader.GetOrdinal("id");
        int usernameOrdinal = reader.GetOrdinal("username");
        int passwordOrdinal = reader.GetOrdinal("password");
        int createdAtOrdinal = reader.GetOrdinal("created_at");

        return new User
        {
            Id = reader.GetInt32(idOrdinal),
            Username = reader.GetString(usernameOrdinal),
            Password = reader.GetString(passwordOrdinal),
            CreatedAt = reader.GetDateTime(createdAtOrdinal)
        };
    }

    public async Task<bool> ValidateCredentialsAsync(string username, string password, CancellationToken cancellationToken = default)
    {
        User? user = await GetByUsernameAsync(username, cancellationToken);
        if (user is null)
        {
            return false;
        }

        return _passwordValidator.Matches(password, user.Password);
    }
}
