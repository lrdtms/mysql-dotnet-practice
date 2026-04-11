namespace mysql_dotnet_practice.Authentication;

public sealed class PlaintextPasswordValidator : IPasswordValidator
{
    public bool Matches(string providedPassword, string storedPassword)
    {
        return string.Equals(providedPassword, storedPassword, StringComparison.Ordinal);
    }
}
