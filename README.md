# Shifts Logger

Shifts Logger is a two-part .NET application for recording worker shifts. It provides a REST API for storing workers and shift records in SQL Server and a Spectre.Console client for managing the data from an interactive terminal menu.

## Features

- Create, view, update, and delete workers
- Create, view, update, and delete shifts
- Select a worker when creating or editing a shift
- Display shift duration and worker names in the console
- Prevent duplicate worker names
- Prevent a worker from having more than one shift on the same date
- Validate shift start and end times
- Validate names and date/time input in the console client
- Store application data in SQL Server
- Automatically apply Entity Framework migrations at API startup

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server LocalDB, or another SQL Server instance configured in `appsettings.json`

## Setup

1. Clone or download the repository:

```bash
git clone <repository-url>
cd CodeReviews.Console.ShiftsLogger
```

2. Confirm that the SQL Server connection string in `Thikoon24.ShiftsLogger/ShiftsLogger.Api/appsettings.json` points to an available SQL Server instance. The included configuration uses SQL Server LocalDB.

3. Start the API:

```bash
dotnet run --project Thikoon24.ShiftsLogger/ShiftsLogger.Api/ShiftsLogger.Api.csproj --launch-profile http
```

The API will be available at `http://localhost:5134`. In Development mode, Swagger UI is also available through the API host.

4. In a separate terminal, start the console application:

```bash
dotnet run --project Thikoon24.ShiftsLogger/ShitfsLogger.Console/ShitfsLogger.Console.csproj
```

You can also open `Thikoon24.ShiftsLogger/ShiftsLogger.slnx` in Visual Studio and configure both applications to start together.

## Configuration

The `ConnectionStrings:DefaultConnection` setting in `Thikoon24.ShiftsLogger/ShiftsLogger.Api/appsettings.json` configures the SQL Server connection. The default value uses SQL Server LocalDB and creates a database named `ShiftsDB`:

```json
{
  "ConnectionStrings": {
	"DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=ShiftsDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Change this connection string if you want to use a different SQL Server instance. On startup, the API applies Entity Framework migrations to create or update the database. The SQL Server account must have permission to access and update the configured database.

The console client sends requests to `http://localhost:5134/api/`. If the API runs on another address, update the `BaseAddress` in `Thikoon24.ShiftsLogger/ShitfsLogger.Console/Program.cs`.

## How It Works

At startup, the API creates the Entity Framework database context and applies its migrations. Workers and shifts are stored in SQL Server, with a worker-to-shifts one-to-many relationship.

Use the terminal menu to manage workers and shifts. Creating a shift requires an existing worker and a start time that is earlier than the end time. The API and console client both check that a worker does not already have another shift on the same date.

The API exposes worker and shift CRUD endpoints:

- `/api/workers`
- `/api/shifts`

Swagger provides an interactive list of available endpoints when the API is running in the Development environment.

## Tests

The solution includes MSTest validation tests for worker names and date/time input. Run them with:

```bash
dotnet test Thikoon24.ShiftsLogger/ShitfsLogger.Console.Tests/ShitfsLogger.Console.Tests.csproj
```

## Development Challenges

- Building a separate API and console client required carefully defining the HTTP contract and keeping the data models consistent between projects.
- Setting up Entity Framework Core with SQL Server LocalDB, migrations, relationships, and seeded data was a useful first step toward understanding persistent application architecture.
- Adding validation at more than one layer helped prevent invalid shifts from reaching the database while also giving the console user immediate, readable feedback.
- Enforcing unique worker names and unique worker-per-date shifts required the right combination of database indexes and service-level checks.
