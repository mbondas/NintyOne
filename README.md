# NinetyOne CSV Parse

An ASP.NET Core 8 Web API for importing student scores from CSV data and retrieving individual or highest scores. Scores are stored in SQL Server through `Microsoft.Data.SqlClient`.

## Prerequisites

- .NET 8 SDK
- SQL Server LocalDB (the default configuration), or another accessible SQL Server instance

## Configure the database

The application reads `ConnectionStrings:DefaultConnection` from `NinetyOneCSVParse/appsettings.json`. The included value uses LocalDB and the `master` database:

```json
"DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=master;Trusted_Connection=True;TrustServerCertificate=True;"
```

Replace it with a suitable connection string if LocalDB is not available. On first use, the API creates a `Scores` table and seeds it with five sample records.

## Run the API

```powershell
dotnet restore
dotnet run --project .\NinetyOneCSVParse\NinetyOneCSVParse.csproj --launch-profile https
```

When run with the supplied HTTPS profile, Swagger is available at `https://localhost:7033/swagger`. The HTTP endpoint is `http://localhost:5191`.

## API endpoints

| Method | Route | Description |
| --- | --- | --- |
| `GET` | `/api/scores/{name}` | Returns the first score matching `name`, or `404 Not Found`. |
| `GET` | `/api/scores/top` | Returns every score tied for the highest stored score. |
| `POST` | `/api/scores` | Parses CSV content and bulk-inserts the rows. |

### Import scores

Send a JSON object whose `csv` property is a CSV string with a header row. The expected columns are `Name,Score`.

```powershell
$body = @{ csv = "Name,Score`nJohn,100`nJane,90" } | ConvertTo-Json
Invoke-RestMethod -Method Post -Uri 'https://localhost:7033/api/scores' -ContentType 'application/json' -Body $body
```

The current importer expects a header row, comma-separated values, and an integer score in each data row.

## Test

```powershell
dotnet test
```

The test project covers the score service and controller behavior using xUnit, Moq, and FluentAssertions.
