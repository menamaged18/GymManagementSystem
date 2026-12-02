# Gym Management System

An ASP.NET Core MVC application for managing gym members, trainers, workout sessions, plans, memberships, and session bookings. It uses SQL Server for persistence and ASP.NET Core Identity for sign-in and roles.

## Features

- Member profiles and health records, including profile photo uploads.
- Trainer and workout-session management.
- Membership plan management and member subscriptions.
- Session bookings, cancellations, and attendance-related member lists.
- User registration and sign-in with `Admin` and `Member` roles.
- EF Core migrations and demo data applied automatically when the app starts.

## Technology and layout

- .NET 10 / ASP.NET Core MVC
- Entity Framework Core 10 with SQL Server
- ASP.NET Core Identity
- AutoMapper

The solution is divided into three projects:

| Project | Responsibility |
| --- | --- |
| `GymManagementSystem.PL` | MVC web app, views, authentication, and startup/configuration |
| `GymManagementSystem.BLL` | Business logic, services, and DTOs |
| `GymManagementSystem.DAL` | Entities, repositories, database context, and EF Core migrations |

## Run with Docker Compose (recommended)

### Requirements

- Docker Desktop (or Docker Engine) with the Docker Compose v2 plugin.

### Start

From the repository root, create a local environment file and set a strong SQL Server password. The password must satisfy SQL Server's password policy (at least 8 characters, including uppercase, lowercase, a digit, and a symbol).

**PowerShell:**

```powershell
Copy-Item .env.example .env
notepad .env
```

**macOS/Linux:**

```sh
cp .env.example .env
```

Edit `.env` and replace the example password before starting the services. Then run:

```sh
docker compose up --build
```

Open <http://localhost:8080>. Compose starts SQL Server, waits for it to become healthy, then starts the web app. At startup the app applies database migrations, creates the `Admin` and `Member` roles, creates a default administrator if needed, and loads the demo gym records into an empty database.

Demo administrator credentials:

- **Email:** `admin@gym.local`
- **Password:** `Admin123!`

These credentials are for local demonstration only. Do not expose this setup to the internet or use the seeded credentials in a real deployment; change the default administrator provisioning and configure production secrets before deployment.

### Useful Compose commands

```sh
docker compose logs -f web       # Follow web app logs
docker compose logs -f db        # Follow SQL Server logs
docker compose stop              # Stop containers, keep data
docker compose down              # Remove containers, keep named volumes
docker compose down -v           # Remove containers and permanently delete database/uploads
```

The database and uploaded member photos are stored in named volumes. The SQL Server port is exposed only on the local machine at `localhost:1435` by default. Change the optional `WEB_PORT` or `SQL_PORT` variables in `.env` if those ports are already in use.

## Run locally with the .NET SDK

### Requirements

- .NET 10 SDK.
- A SQL Server instance reachable from your machine (local SQL Server, or the database service started through Compose).

Set the connection string through the `ConnectionStrings__GymDb` environment variable so you don't need to put credentials in the tracked `appsettings.json` file. The value below uses the SQL Server container and the default Compose port; replace the password with the same value configured in `.env`.

**PowerShell:**

```powershell
docker compose up -d db
$env:ConnectionStrings__GymDb = 'Server=localhost,1435;Database=GymManagementSystem;User Id=sa;Password=YOUR_SQL_SA_PASSWORD;TrustServerCertificate=True;Encrypt=False'
dotnet run --project GymManagementSystem.PL/GymManagementSystem.PL.csproj --launch-profile http
```

**macOS/Linux:**

```sh
docker compose up -d db
export ConnectionStrings__GymDb='Server=localhost,1435;Database=GymManagementSystem;User Id=sa;Password=YOUR_SQL_SA_PASSWORD;TrustServerCertificate=True;Encrypt=False'
dotnet run --project GymManagementSystem.PL/GymManagementSystem.PL.csproj --launch-profile http
```

For a locally installed SQL Server, use its host, port, and credentials in the connection string instead. The `http` launch profile serves the app at <http://localhost:5181>. The app applies migrations and seeds demo data on first startup.

## Configuration

- `ConnectionStrings__GymDb` overrides the `GymDb` connection string in `appsettings.json` using standard ASP.NET Core configuration.
- Docker Compose reads `SQL_SA_PASSWORD` from the untracked `.env` file. Optional `WEB_PORT` and `SQL_PORT` variables change the host ports (defaults: `8080` and `1435`).
- Never commit `.env` or production credentials. Use a managed secrets mechanism for deployments.

## Stop the application

If running with Compose, use `docker compose down` to stop and remove the containers while retaining data. To delete the database and uploaded photos as well, use `docker compose down -v`.
