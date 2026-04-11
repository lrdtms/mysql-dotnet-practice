# Copilot Project Tracker

Last updated: 2026-04-11
Project: mysql-dotnet-practice

## 1) Project purpose
A learning-focused .NET 10 solution with a console client that authenticates through an ASP.NET API backed by MySQL in Docker.

Current behavior:
- Console client starts menu loop (Login / Exit) and reads credentials from stdin.
- Console client sends credentials to `POST /api/auth/login`.
- API performs repository-based credential validation against MySQL.
- API returns success/failure payload to the console client.

Important scope note:
- Password handling remains intentionally insecure (plaintext) for educational use only.
- API contracts avoid returning password data.

## 2) High-level architecture
Layers and flow:
1. Console client (`app`) composes HTTP client services and runs menu loop.
2. API (`api`) exposes auth endpoint and orchestrates authentication services.
3. Shared core library (`core`) contains auth abstractions, repository, connection, and user model.
4. Repository reads user data from MySQL and uses password validator to compare.
5. Database connection wrapper handles retry logic for startup timing.

Data flow (login path):
- app/Program.cs -> AuthApiClient.LoginAsync
- HTTP POST -> api/AuthController.Login
- IAuthenticationProvider (RepositoryAuthenticationProvider) -> UserRepository.ValidateCredentialsAsync
- UserRepository.GetByUsernameAsync -> DatabaseConnection.OpenAsync -> SQL query
- UserRepository -> IPasswordValidator.Matches
- API returns JSON result -> console prints success/failure message

## 3) Source map
Entry and composition:
- app/Program.cs: console startup, DI wiring, menu loop, login prompt and response output.
- app/src/Api/AuthApiClient.cs: API client abstraction for `/api/auth/login`.

API host:
- api/Program.cs: API startup, DI registrations, problem details, health endpoint.
- api/Controllers/AuthController.cs: login endpoint and response mapping.
- api/Contracts/LoginRequest.cs: request payload.
- api/Contracts/LoginResponse.cs: response payload.

Authentication:
- core/src/Authentication/IAuthenticationProvider.cs: auth abstraction.
- core/src/Authentication/RepositoryAuthenticationProvider.cs: provider delegating to repository.
- core/src/Authentication/IPasswordValidator.cs: password comparison abstraction.
- core/src/Authentication/PlaintextPasswordValidator.cs: current plaintext comparator (Ordinal string equality).

Data access:
- core/src/Database/DatabaseConnection.cs: builds connection from configuration and retries opening MySQL connection.
- core/src/Database/UserRepository.cs: query by username and validate credentials.

Domain model:
- core/src/Models/User.cs: maps id, username, password, created_at.

Infrastructure and config:
- app/appsettings.json: API base URL for local console client.
- api/appsettings.json: default local MySQL connection and retry settings for API.
- api/Dockerfile: API container build/runtime definition.
- docker-compose.yml: MySQL and API containers with health dependency.
- sql/init.sql: users table creation + demo seed user.
- app/mysql-dotnet-practice.csproj: net10.0 console client project + HTTP client dependencies.
- core/mysql-dotnet-practice-core.csproj: shared core library dependencies.
- api/mysql-dotnet-practice-api.csproj: ASP.NET Core API project.

## 4) Runtime and operations
Local runbook:
1. Start DB + API: docker compose up -d
2. Verify: docker compose ps, docker compose logs mysql, docker compose logs api
3. Run console client: dotnet run --project app/mysql-dotnet-practice.csproj
4. Login with test user:
   - Username: demo
   - Password: demo123
5. Stop services: docker compose down
6. Reset DB: docker compose down -v and docker compose up -d

Connection assumptions:
- Console client connects to API at http://localhost:5000 by default.
- API container connects to MySQL service name `mysql` on port 3306.
- DB name is practice_db.
- Root credentials are expected from compose environment values.

## 5) Dependencies
NuGet packages:
- Microsoft.Extensions.Configuration (10.0.5)
- Microsoft.Extensions.Configuration.Json (10.0.5)
- Microsoft.Extensions.DependencyInjection (10.0.5)
- Microsoft.Extensions.Http (10.0.0)
- Microsoft.AspNetCore.OpenApi (10.0.5)
- Microsoft.Extensions.Configuration.Abstractions (10.0.0)
- MySql.Data (9.6.0)

## 6) Security and risk register
Current known risks:
- Plaintext password storage and comparison.
- Root DB user used from API connection string.
- Credentials in appsettings.json and compose env (not secret-managed).
- No account lockout/rate limit.
- Console password input is visible as typed characters.
- API currently has no token-based auth for subsequent protected operations.

Mitigation roadmap (ordered):
1. Replace plaintext validator with password hash verification (Argon2id/bcrypt).
2. Migrate schema from password column to password_hash (+ optional salt/params metadata).
3. Add token issuance (JWT) and downstream token validation for protected endpoints.
4. Create and use least-privilege DB user for API DB access.
5. Move credentials to secure local secret storage for dev and managed identity/secrets in hosted env.
6. Add throttling or lockout policy and auth event auditing.

## 7) Quality status
What exists:
- Clear separation of concerns via interfaces and classes.
- Retry strategy for DB startup race conditions.
- Basic SQL parameterization for username lookup.
- Console client and DB are now decoupled by API boundary.

What is missing:
- Automated tests (unit/integration).
- Input hardening and password masking in console UI.
- Structured logging and diagnostics.
- CI checks and style/test gates.

## 8) Suggested backlog
Near-term (small effort):
- [ ] Add unit tests for PlaintextPasswordValidator behavior.
- [ ] Add unit tests for UserRepository credential outcomes using doubles/mocks.
- [ ] Mask password input in console UI.
- [ ] Add .env.example with required compose variables.

Medium-term:
- [ ] Introduce hashed password validator and migration script.
- [ ] Add dedicated DB user with least privilege in init process.
- [ ] Add login attempt throttling/lockout.
- [ ] Add JWT-based authentication for protected API routes.
- [ ] Add simple structured logging (success/failure without sensitive values).

Long-term:
- [ ] Add integration tests against containerized MySQL in CI.
- [ ] Split into application/domain/infrastructure projects if complexity grows.
- [ ] Add observability hooks and audit reporting.

## 9) Change log template
Use this section to keep a rolling summary of project updates.

- 2026-04-11: Refactored to API-first architecture with new core and api projects; console now authenticates via HTTP API; Docker Compose runs MySQL + API.
- YYYY-MM-DD: <change summary>

## 10) Copilot working notes
Conventions for future edits:
- Keep learning-focused simplicity unless a change request asks for production hardening.
- Prefer interface-based changes to preserve testability.
- Keep SQL parameterized and avoid dynamic SQL.
- Any security upgrade should update README.md and this tracker together.
- Keep console app free of direct database dependencies.
