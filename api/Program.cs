var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddHealthChecks();
builder.Services.AddProblemDetails();
builder.Services.AddSingleton<mysql_dotnet_practice.Database.DatabaseConnection>();
builder.Services.AddSingleton<mysql_dotnet_practice.Database.UserRepository>();
builder.Services.AddSingleton<mysql_dotnet_practice.Authentication.IPasswordValidator, mysql_dotnet_practice.Authentication.PlaintextPasswordValidator>();
builder.Services.AddSingleton<mysql_dotnet_practice.Authentication.IAuthenticationProvider, mysql_dotnet_practice.Authentication.RepositoryAuthenticationProvider>();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseExceptionHandler();

app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();
