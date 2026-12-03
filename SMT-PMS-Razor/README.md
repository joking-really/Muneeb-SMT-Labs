# Axovion Commerce PMS (ASP.NET Core 8.0 Razor Pages + ADO.NET Repository Pattern)

Original implementation by **Muneeb Ur Rehman** combining clean Repository Pattern interfaces, parameterized ADO.NET (`Microsoft.Data.Sqlite` by default for zero-config execution, plus `Microsoft.Data.SqlClient` + `Data/schema_sqlserver.sql` for SQL Server LocalDB), PBKDF2-SHA256 authentication, and role-based cookie policies.

## Demo Accounts (Seeded Automatically)
| Role | Email | Password |
|---|---|---|
| Admin | `admin@axovion.local` | `Admin@123` |
| Stock Manager | `manager@axovion.local` | `Manager@123` |
| Customer | `customer@axovion.local` | `Customer@123` |

*Optional Registration Secret Codes:* `ANYONEUSEIT` or `AXOVION-ADMIN` (`Admin`), `STOCKMANAGER` (`Stock Manager`).

## Run Locally
```powershell
cd SMT-PMS-Razor
dotnet run
```
To switch to SQL Server LocalDB, change `"Database": { "Provider": "SqlServer" }` inside `appsettings.json`.
