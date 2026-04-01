# Running the application (.NET 8)

This solution already targets **.NET 8.0**. You can build and run it without further code changes once the runtime and database are available.

## Prerequisites
- .NET 8 SDK installed (verify with `dotnet --info`).
- SQL Server instance reachable from the container/host.
- Business API base URL (defaults to `http://localhost:6846/` in `Web.Cooperation/appsettings.json`).

## Configure the database connection
1. Update the connection string in both `Web.Cooperation/appsettings.json` and `Cooperative/appsettings.json` to point to your SQL Server.
2. If you want EF Core to create/update the schema, run (after installing the SDK and ensuring SQL Server is reachable):
   ```bash
   dotnet ef database update --project Web.Cooperation/Web.Cooperation.csproj --startup-project Web.Cooperation/Web.Cooperation.csproj
   ```

## Build and test
```bash
dotnet restore Cooperative.sln
dotnet build Cooperative.sln
dotnet test Cooperative.sln
```

## Run the web app
```bash
dotnet run --project Web.Cooperation/Web.Cooperation.csproj
```

The site will listen on the ports configured in `launchSettings.json`. Ensure the Business API is reachable at the configured base URL when exercising features that call it (e.g., projections, simulations, herd operations).
