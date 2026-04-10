# mysql-dotnet-practice

Simple .NET 10 console login demo backed by MySQL in Docker.

## What this project does
- Runs MySQL in a container using Docker Compose.
- Seeds a demo user into the `users` table.
- Runs a .NET console app that asks for username/password and validates credentials.

## Important note
This project intentionally uses plaintext password comparison for learning purposes.
Do not use this approach in production.

## Prerequisites
- .NET SDK 10
- Docker Desktop (or Docker Engine with Compose)

## Run
1. Start MySQL container:

```powershell
docker compose up -d
```

2. Check container health/logs:

```powershell
docker compose ps
docker compose logs mysql
```

3. Run app:

```powershell
dotnet run
```

4. Login with seeded user:
- Username: `demo`
- Password: `demo123`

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
2. Add account lockout / throttling on repeated failures.
3. Move DB credentials to secure secret storage.
4. Enforce TLS and non-root DB user permissions.
5. Add audit logging with sensitive-data redaction.
