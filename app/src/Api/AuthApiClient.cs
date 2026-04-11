using System.Net.Http.Json;
using Microsoft.Extensions.Configuration;

namespace mysql_dotnet_practice.Api;

public sealed class AuthApiClient
{
    private readonly HttpClient _httpClient;

    public AuthApiClient(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;

        string? baseUrl = configuration["Api:BaseUrl"];
        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            throw new InvalidOperationException("Api:BaseUrl is required.");
        }

        _httpClient.BaseAddress = new Uri(baseUrl);
        _httpClient.Timeout = TimeSpan.FromSeconds(10);
    }

    public async Task<LoginResult> LoginAsync(string username, string password, CancellationToken cancellationToken = default)
    {
        LoginRequest request = new()
        {
            Username = username,
            Password = password
        };

        using HttpResponseMessage response = await _httpClient.PostAsJsonAsync("api/auth/login", request, cancellationToken);

        LoginResponse? payload = await response.Content.ReadFromJsonAsync<LoginResponse>(cancellationToken: cancellationToken);
        if (payload is null)
        {
            return new LoginResult(false, "API returned an empty response.");
        }

        return new LoginResult(payload.Success, payload.Message);
    }
}

public sealed class LoginRequest
{
    public string Username { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;
}

public sealed class LoginResponse
{
    public bool Success { get; set; }

    public string Message { get; set; } = string.Empty;
}

public sealed record LoginResult(bool Success, string Message);
