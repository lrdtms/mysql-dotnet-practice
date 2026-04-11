using mysql_dotnet_practice.Database;

namespace mysql_dotnet_practice.Authentication;

public sealed class RepositoryAuthenticationProvider : IAuthenticationProvider
{
    private readonly UserRepository _userRepository;

    public RepositoryAuthenticationProvider(UserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public Task<bool> AuthenticateAsync(string username, string password, CancellationToken cancellationToken = default)
    {
        return _userRepository.ValidateCredentialsAsync(username, password, cancellationToken);
    }
}
