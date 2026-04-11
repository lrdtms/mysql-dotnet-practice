namespace mysql_dotnet_practice.Authentication;

public interface IAuthenticationProvider
{
    Task<bool> AuthenticateAsync(string username, string password, CancellationToken cancellationToken = default);
}
