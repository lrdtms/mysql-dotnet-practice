using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using mysql_dotnet_practice.Api;

IServiceProvider services = BuildServices();
AuthApiClient authApiClient = services.GetRequiredService<AuthApiClient>();

Console.WriteLine("MySQL Console Login Demo (.NET 10)");
Console.WriteLine("This client authenticates through the ASP.NET API.");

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
			await LoginAsync(authApiClient);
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
	serviceCollection.AddHttpClient<AuthApiClient>();

	return serviceCollection.BuildServiceProvider();
}

static async Task LoginAsync(AuthApiClient authApiClient)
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

	try
	{
		LoginResult result = await authApiClient.LoginAsync(username, password);
		if (!result.Success)
		{
			Console.WriteLine($"Login failed: {result.Message}");
			return;
		}

		Console.WriteLine("Login successful.");
	}
	catch (Exception ex)
	{
		Console.WriteLine($"Unable to reach authentication API: {ex.Message}");
	}
}
