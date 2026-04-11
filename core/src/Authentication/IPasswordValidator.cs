namespace mysql_dotnet_practice.Authentication;

public interface IPasswordValidator
{
    bool Matches(string providedPassword, string storedPassword);
}
