namespace mysql_dotnet_practice_api.Contracts;

public sealed class LoginResponse
{
    public bool Success { get; set; }

    public string Message { get; set; } = string.Empty;
}
