# Muneeb Ur Rehman - SMT ASP.NET Core 8.0 Labs

Three complete, build-verified ASP.NET Core 8.0 web applications implemented by **Muneeb Ur Rehman** covering Razor Pages CRUD, MVC architecture with file uploads, and Role-Based Product Management with the Repository Pattern and ADO.NET.

## Labs & Report Included

| Lab / Deliverable | Project | Stack & Pattern | Entry |
|---|---|---|---|
| **Report (Word)** | **Complete Lab Documentation** | `.docx` report with schemas, key code & live screenshots | [`Muneeb-SMT-Labs-Report.docx`](Muneeb-SMT-Labs-Report.docx) |
| **1. Razor Pages CRUD** | **ApexWorkstations** | ASP.NET Core 8.0 Razor Pages + `Microsoft.Data.Sqlite` (`Computers` CRUD, KPI summary, search & status filter) | [`SMT-CRUD-Razor/`](SMT-CRUD-Razor/README.md) |
| **2. Lab 9 MVC Store** | **Axovion Hardware Store** | ASP.NET Core 8.0 MVC + SQLite `Data/setup.sql` + `PRAGMA table_info` migration + validated image uploads (`5 MB`) | [`SMT-Lab9-MVC/`](SMT-Lab9-MVC/README.md) |
| **3. Commerce PMS** | **Axovion Commerce PMS** | ASP.NET Core 8.0 Razor Pages + Repository Pattern + Dual-Provider ADO.NET (SQLite / SQL Server) + PBKDF2 Auth + Role Policies + Transactional Checkout | [`SMT-PMS-Razor/`](SMT-PMS-Razor/README.md) |

## Quick Start (.NET 8 SDK)

Run any lab with zero external database setup required:

```powershell
# Lab 1: Workstation Inventory (Razor Pages)
dotnet run --project SMT-CRUD-Razor/WorkstationInventory.csproj

# Lab 2: Hardware Store (MVC)
dotnet run --project SMT-Lab9-MVC/AxovionHardwareMvc.csproj

# Lab 3: Role-Based PMS (Razor Pages + ADO.NET)
dotnet run --project SMT-PMS-Razor/AxovionPMS.csproj
```
