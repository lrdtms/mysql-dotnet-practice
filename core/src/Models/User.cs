namespace mysql_dotnet_practice.Models;

public sealed class User
{
    public int Id { get; set; }

    public string Username { get; set; } = string.Empty;

    // Intentionally plaintext for learning; replace with password hash in a future security phase.
    public string Password { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}
