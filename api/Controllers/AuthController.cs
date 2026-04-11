using Microsoft.AspNetCore.Mvc;
using mysql_dotnet_practice.Authentication;
using mysql_dotnet_practice_api.Contracts;

namespace mysql_dotnet_practice_api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController : ControllerBase
{
    private readonly IAuthenticationProvider _authenticationProvider;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthenticationProvider authenticationProvider, ILogger<AuthController> logger)
    {
        _authenticationProvider = authenticationProvider;
        _logger = logger;
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
        {
            ValidationProblemDetails details = new(new Dictionary<string, string[]>
            {
                ["credentials"] = ["Username and password are required."]
            });
            return BadRequest(details);
        }

        bool isAuthenticated = await _authenticationProvider.AuthenticateAsync(request.Username, request.Password, cancellationToken);
        if (!isAuthenticated)
        {
            _logger.LogInformation("Login failed for username {Username}.", request.Username);
            return Unauthorized(new LoginResponse
            {
                Success = false,
                Message = "Invalid username or password."
            });
        }

        _logger.LogInformation("Login succeeded for username {Username}.", request.Username);
        return Ok(new LoginResponse
        {
            Success = true,
            Message = "Login successful."
        });
    }
}
