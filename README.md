# Golazo Backend

Backend for the Golazo football match reservation platform. It is built on .NET 9 with four layered projects: domain, application, infrastructure, and presentation (the API host). PostgreSQL is the primary datastore, JWT is used for authentication, and Swagger documents the HTTP API.

## Project Layout
- `Golazo.Backend.Domain`: Entities, enums (roles, ordering), repository interfaces, and configuration models (`JwtOptions`, `PostgresOptions`, `FrontendOptions`).
- `Golazo.Backend.Application`: Use cases, DTOs/VM mappings, services (email, JWT, WebSocket handling), validation helpers, and domain exceptions.
- `Golazo.Backend.Infrastructure`: EF Core DbContext, migrations, repository implementations, background worker/queue, and database seeders (roles + default admin).
- `Golazo.Backend.Presentation`: The API host: controllers, request/response models, exception-handling middleware, AutoMapper profiles, and startup (`Program.cs`: Serilog, Swagger, CORS, WebSocket endpoint, automatic migrations + seeding, appsettings).

## Tech Stack
- .NET 9, ASP.NET Core, EF Core 9 (Npgsql provider), ASP.NET Identity
- PostgreSQL
- Serilog (console + rolling file logs under `Golazo.Backend.Presentation/logs`)
- AutoMapper, Swagger/Swashbuckle, API Versioning
- MailKit/MimeKit for SMTP email, JWT auth, WebSockets for live seat updates

## Prerequisites
- .NET SDK 9.0+
- PostgreSQL 14+ (local or container)
- Docker (optional, for containerized run)

## Configuration
App config is read from `appsettings*.json` plus environment variables (loaded via `.env`). Key variables:

```
ASPNETCORE_ENVIRONMENT=Development

# PostgreSQL
Postgres__Host=localhost
Postgres__Port=5432
Postgres__DB=golazo_db
Postgres__User=postgres
Postgres__Password=postgres
PGUSER=postgres

# JWT
JwtSettings__SecretKey=your-256-bit-secret

# Frontend
Frontend__LoginPageLink=http://localhost:5173/login

# Tokens & OTP (override defaults if needed)
Tokens__AuthTokenDays=1
OtpSettings__EmailVerificationValidityMinutes=10
OtpSettings__EmailVerificationResendMinutes=1

# SMTP
SMTP_SERVER=smtp.gmail.com
SMTP_PORT=587
SMTP_USER=you@example.com
SMTP_PASS=yourpassword
FROM_EMAIL=you@example.com
```

Place these in `Golazo.Backend.Presentation/.env` (or a root `.env`) before running. The app constructs the PostgreSQL connection string from the `Postgres__*` values.

## Configuration
`appsettings.json` and `appsettings.Development.json` are git-ignored (they hold local settings and secrets). A committed template, `Golazo.Backend.Presentation/appsettings.example.json`, lists every setting (Postgres, Frontend, JwtSettings, OtpSettings, Tokens, Serilog). Create your local files from it:
```
cd Golazo.Backend.Presentation
cp appsettings.example.json appsettings.json
cp appsettings.example.json appsettings.Development.json
```
On Windows PowerShell use `Copy-Item appsettings.example.json appsettings.json` (and the same for `appsettings.Development.json`).

Then edit the values marked `CHANGE_ME` (Postgres password, `JwtSettings:SecretKey`). Values in `.env` / environment variables override the JSON files, so you can instead leave the placeholders and set the `Postgres__*`, `JwtSettings__SecretKey`, … keys shown above. SMTP settings (`SMTP_*`, `FROM_EMAIL`) are read only from environment variables.

## Running Locally (dotnet)
0) Make sure `appsettings.json` exists (see Configuration above) and a PostgreSQL instance is reachable.
1) Restore dependencies:
```
dotnet restore
```
2) (Optional) Apply migrations manually if you prefer explicit control:
```
dotnet ef database update --project Golazo.Backend.Infrastructure
```
   Migrations are applied automatically on startup as well.
3) Run the host app:
```
dotnet run --project Golazo.Backend.Presentation
```
4) Open Swagger UI at `http://localhost:8080/swagger` (port may differ if you change `launchSettings.json` or container mapping).

## Running with Docker
1) Create `appsettings.json` from the example (see Configuration) and ensure the `.env` file is available to Docker (path used in `docker-compose.yml`: `Golazo.Backend.Presentation/.env`).
2) Build and start:
```
docker compose up --build
```
   - API: `http://localhost:8080`
   - PostgreSQL: `localhost:5432` (volume `pgdata` persists data)

## Data & Seeding
- EF Core migrations live in `Golazo.Backend.Infrastructure/Migrations`.
- On startup, migrations are applied and seeders run:
  - Roles from `UserRoles` enum
  - Default admin: `admin1@golazo.com` / `AdminUser@123` (email confirmed)

## API Notes
- Base path: `api/v1/...` (API versioning enabled).
- Controllers: auth, admin, user, team, stadium, match, reservation, referee, linesman, seat.
- Authentication: JWT bearer; tokens issued to cookie `AccessToken` during login/confirm-email.
- Real-time seats: WebSocket endpoint at `/api/seats/live` handled by `GetMatchSeatsWebSocketHandler`.
- Swagger doc name: `v-all`.

## Logging & Observability
- Serilog writes to console and rolling files `logs/log-<yyyyMMdd>.txt` (configured in the `Serilog` section of `appsettings.json`).
- Correlation IDs are included in log output; middleware handles global exceptions.

## Handy Commands
- Run tests (if/when added): `dotnet test`
- Update database after model changes: `dotnet ef migrations add <Name> --project Golazo.Backend.Infrastructure`


