# mysql-dotnet-practice

Simple .NET 10 authentication demo with a console client, an ASP.NET API, and MySQL in Docker.

## What this project does
- Runs MySQL and the ASP.NET API in containers using Docker Compose.
- Seeds a demo user into the `users` table.
- Runs a .NET console client locally.
- Sends login credentials from the console client to the API.
- Keeps all database access inside the API layer.

## Important note
This project intentionally uses plaintext password comparison for learning purposes.
Do not use this approach in production.

## Prerequisites
- .NET SDK 10
- Docker Desktop (or Docker Engine with Compose)

## Architecture
Login flow:
1. Console client (`app`) reads username/password.
2. Console client calls `POST /api/auth/login`.
3. API validates credentials via core repository services.
4. API returns success/failure response to console client.

## Run
From the repository root (`mysql-dotnet-practice`):

1. Start MySQL and API containers:

```powershell
docker compose up -d
```

2. Check container health/logs:

```powershell
docker compose ps
docker compose logs mysql
docker compose logs api
```

3. Run console client locally:

```powershell
dotnet run --project app/mysql-dotnet-practice.csproj
```

4. Login with seeded user:
- Username: `demo`
- Password: `demo123`

5. Optional API direct test:

```powershell
Invoke-RestMethod -Method Post -Uri http://localhost:5000/api/auth/login -ContentType "application/json" -Body '{"username":"demo","password":"demo123"}'
```

## Stop
```powershell
docker compose down
```

## Reset database state
```powershell
docker compose down -v
docker compose up -d
```

## Future security upgrade path
1. Replace `PlaintextPasswordValidator` with Argon2id/bcrypt hashing.
2. Add JWT issuance and token validation in API.
3. Add account lockout / throttling on repeated failures.
4. Move DB credentials to secure secret storage.
5. Enforce TLS and non-root DB user permissions.
6. Add audit logging with sensitive-data redaction.
