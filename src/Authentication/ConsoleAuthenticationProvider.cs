using mysql_dotnet_practice.Database;

namespace mysql_dotnet_practice.Authentication;

public sealed class ConsoleAuthenticationProvider : IAuthenticationProvider
{
    private readonly UserRepository _userRepository;

    public ConsoleAuthenticationProvider(UserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public Task<bool> AuthenticateAsync(string username, string password)
    {
        return _userRepository.ValidateCredentialsAsync(username, password);
    }
}
