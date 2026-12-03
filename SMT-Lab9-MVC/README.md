# Axovion Hardware Store - ASP.NET Core 8.0 MVC + SQLite (Lab 9)

Original implementation by **Muneeb Ur Rehman** demonstrating Model-View-Controller separation with parameterized SQLite queries, startup DDL/seed script (`Data/setup.sql`), schema guardrails (`PRAGMA table_info`), and validated product image uploads (`wwwroot/uploads/products`).

## MVC Architecture Walkthrough
- **Model (`Models/Product.cs`):** Defines product fields (`Name`, `Category`, `Description`, `Price`, `Stock`, `ImagePath`) and DataAnnotations validation rules.
- **Data (`Data/StoreDatabase.cs`, `Data/setup.sql`):** Initializes `App_Data/axovion_store.db` on startup, verifies `ImagePath` via `PRAGMA table_info`, and executes parameterized `Microsoft.Data.Sqlite` queries.
- **Controller (`Controllers/ProductsController.cs`):** Handles Index (search & category filter), Details, Create, Edit, and Delete plus JPG/PNG/GIF/WEBP upload validation up to 5 MB.
- **Views (`Views/Products/*`, `Views/Home/Index.cshtml`):** Server-rendered Razor views using a shared form partial `_ProductForm.cshtml`.

## Run Locally
```powershell
cd SMT-Lab9-MVC
dotnet run
```
