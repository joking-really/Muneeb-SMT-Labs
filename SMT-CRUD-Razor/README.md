# ApexWorkstations - Computer Inventory Management (ASP.NET Core 8.0 Razor Pages + SQLite)

Original implementation by **Muneeb Ur Rehman** demonstrating clean ASP.NET Core Razor Pages CRUD operations backed by embedded SQLite (`Microsoft.Data.Sqlite`).

## Features
- **Dashboard Summary:** Live KPI cards for Total Workstations, In Stock, In Use, Maintenance, and Inventory Value.
- **Full CRUD:** Create, Read & Search, View Details, Edit, and Safe Delete with confirmation details.
- **Zero External DB Setup:** Automatically initializes `computers.db` and seeds 6 starter workstations on first run.
- **Validated Models:** Client-side and server-side DataAnnotations across hardware fields and pricing (`en-US` USD formatting).

## Run Locally
```powershell
cd SMT-CRUD-Razor
dotnet run
```
Open the printed `http://localhost:<port>` URL and navigate to **Workstations** (`/Computers`).
