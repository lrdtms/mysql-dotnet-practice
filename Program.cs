using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using mysql_dotnet_practice.Authentication;
using mysql_dotnet_practice.Database;

IServiceProvider services = BuildServices();
IAuthenticationProvider authenticationProvider = services.GetRequiredService<IAuthenticationProvider>();

Console.WriteLine("MySQL Console Login Demo (.NET 10)");
Console.WriteLine("This app intentionally uses plaintext password checks for learning only.");

bool running = true;
while (running)
{
	Console.WriteLine();
	Console.WriteLine("Choose an option:");
	Console.WriteLine("1. Login");
	Console.WriteLine("2. Exit");
	Console.Write("Selection: ");

	string? selection = Console.ReadLine();
	switch (selection)
	{
		case "1":
			await LoginAsync(authenticationProvider);
			break;
		case "2":
			running = false;
			break;
		default:
			Console.WriteLine("Invalid selection. Try again.");
			break;
	}
}

Console.WriteLine("Goodbye.");

static IServiceProvider BuildServices()
{
	IConfiguration configuration = new ConfigurationBuilder()
		.SetBasePath(AppContext.BaseDirectory)
		.AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
		.Build();

	ServiceCollection serviceCollection = new();
	serviceCollection.AddSingleton(configuration);
	serviceCollection.AddSingleton<DatabaseConnection>();
	serviceCollection.AddSingleton<UserRepository>();
	serviceCollection.AddSingleton<IPasswordValidator, PlaintextPasswordValidator>();
	serviceCollection.AddSingleton<IAuthenticationProvider, ConsoleAuthenticationProvider>();

	return serviceCollection.BuildServiceProvider();
}

static async Task LoginAsync(IAuthenticationProvider authenticationProvider)
{
	Console.Write("Username: ");
	string username = Console.ReadLine() ?? string.Empty;

	Console.Write("Password: ");
	string password = Console.ReadLine() ?? string.Empty;

	if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
	{
		Console.WriteLine("Username and password are required.");
		return;
	}

	bool isAuthenticated = await authenticationProvider.AuthenticateAsync(username, password);
	if (!isAuthenticated)
	{
		Console.WriteLine("Login failed: invalid username or password.");
		return;
	}

	Console.WriteLine("Login successful.");
}
