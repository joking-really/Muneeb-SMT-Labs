using AxovionPMS.Security;

namespace AxovionPMS.Data;

public sealed class DatabaseInitializer
{
    private readonly IDbConnectionFactory _factory;

    public DatabaseInitializer(IDbConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task InitializeAsync()
    {
        using var conn = await _factory.CreateOpenConnectionAsync();

        var ddl = _factory.IsSqlServer ? GetSqlServerDdl() : GetSqliteDdl();
        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = ddl;
            await cmd.ExecuteNonQueryAsync();
        }

        long userCount;
        using (var countUsers = conn.CreateCommand())
        {
            countUsers.CommandText = "SELECT COUNT(*) FROM Users;";
            userCount = Convert.ToInt64(await countUsers.ExecuteScalarAsync() ?? 0L);
        }

        if (userCount == 0)
        {
            var users = new[]
            {
                ("Muneeb Ur Rehman (Admin)", "admin@axovion.local", PasswordHasher.HashPassword("Admin@123"), "Admin", "Axovion Labs, Gulberg III", "Lahore"),
                ("Inventory Manager", "manager@axovion.local", PasswordHasher.HashPassword("Manager@123"), "Stock Manager", "PTUT Campus Store", "Lahore"),
                ("Ali Raza (Customer)", "customer@axovion.local", PasswordHasher.HashPassword("Customer@123"), "Customer", "House 42, Model Town", "Lahore")
            };

            foreach (var (name, email, hash, role, addr, city) in users)
            {
                using var ins = conn.CreateCommand();
                ins.CommandText = """
                    INSERT INTO Users (FullName, Email, PasswordHash, Role, Address, City, CreatedAt)
                    VALUES (@name, @email, @hash, @role, @addr, @city, @created);
                    """;
                _factory.AddParam(ins, "@name", name);
                _factory.AddParam(ins, "@email", email);
                _factory.AddParam(ins, "@hash", hash);
                _factory.AddParam(ins, "@role", role);
                _factory.AddParam(ins, "@addr", addr);
                _factory.AddParam(ins, "@city", city);
                _factory.AddParam(ins, "@created", DateTime.UtcNow.ToString("O"));
                await ins.ExecuteNonQueryAsync();
            }
        }

        long catCount;
        using (var countCats = conn.CreateCommand())
        {
            countCats.CommandText = "SELECT COUNT(*) FROM Categories;";
            catCount = Convert.ToInt64(await countCats.ExecuteScalarAsync() ?? 0L);
        }

        if (catCount == 0)
        {
            var cats = new[]
            {
                ("Laptops", "Developer & engineering notebooks", "primary"),
                ("Workstations", "High-RAM desktop & tower labs", "dark"),
                ("GPUs & Components", "Accelerators, DDR5 kits & NVMe drives", "danger"),
                ("Monitors", "4K & high-refresh studio displays", "info"),
                ("Peripherals", "Mechanical keyboards, mice & docks", "success")
            };

            foreach (var (name, desc, badge) in cats)
            {
                using var ins = conn.CreateCommand();
                ins.CommandText = """
                    INSERT INTO Categories (CategoryName, Description, ColorBadge)
                    VALUES (@name, @desc, @badge);
                    """;
                _factory.AddParam(ins, "@name", name);
                _factory.AddParam(ins, "@desc", desc);
                _factory.AddParam(ins, "@badge", badge);
                await ins.ExecuteNonQueryAsync();
            }
        }

        long prodCount;
        using (var countProds = conn.CreateCommand())
        {
            countProds.CommandText = "SELECT COUNT(*) FROM Products;";
            prodCount = Convert.ToInt64(await countProds.ExecuteScalarAsync() ?? 0L);
        }

        if (prodCount == 0)
        {
            var catIds = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            using (var getCats = conn.CreateCommand())
            {
                getCats.CommandText = "SELECT CategoryId, CategoryName FROM Categories;";
                using var r = await getCats.ExecuteReaderAsync();
                while (await r.ReadAsync())
                {
                    catIds[r.GetString(1)] = r.GetInt32(0);
                }
            }

            var products = new[]
            {
                ("Axovion ThinkPad P16 Studio", "Laptops", 2299.00m, 14, "16-inch i9 developer mobile workstation with 64 GB ECC RAM.", "/images/products/laptop-pro.svg"),
                ("MacBook Pro 16 M4 Max", "Laptops", 3199.00m, 8, "Unified-memory Apple Silicon powerhouse for local ML quantization.", "/images/products/macbook-studio.svg"),
                ("PTUT AI Lab Tower R9", "Workstations", 2649.00m, 5, "Ryzen 9 7950X + dual-NVMe engineering server desktop.", "/images/products/lab-tower.svg"),
                ("RTX 4090 Founder AI GPU", "GPUs & Components", 1799.00m, 4, "24 GB VRAM CUDA accelerator for VLM grounding and fine-tuning.", "/images/products/gpu-accelerator.svg"),
                ("Kingston 64GB DDR5-6000 Kit", "GPUs & Components", 239.00m, 26, "Low-latency dual-channel DDR5 memory kit for heavy builds.", "/images/products/ddr5-kit.svg"),
                ("Samsung 990 Pro 2TB NVMe", "GPUs & Components", 189.00m, 30, "PCIe 4.0 NVMe SSD delivering 7,450 MB/s read throughput.", "/images/products/nvme-ssd.svg"),
                ("LG UltraFine 32 4K OLED", "Monitors", 799.00m, 9, "Factory-calibrated 4K OLED monitor with USB-C 96W hub.", "/images/products/monitor-4k.svg"),
                ("UltraWide 34 Curved Coder", "Monitors", 549.00m, 3, "144Hz WQHD ultrawide display built for multi-pane IDEs.", "/images/products/monitor-wide.svg"),
                ("Keychron Q1 Pro Mechanical", "Peripherals", 199.00m, 18, "Wireless QMK/VIA CNC aluminum mechanical keyboard.", "/images/products/keyboard-q1.svg"),
                ("Thunderbolt 4 Workstation Dock", "Peripherals", 229.00m, 12, "Triple-display 11-port aluminum hub with 2.5Gb Ethernet.", "/images/products/usb-dock.svg")
            };

            foreach (var (name, cat, price, stock, desc, img) in products)
            {
                if (!catIds.TryGetValue(cat, out var catId))
                {
                    continue;
                }
                using var ins = conn.CreateCommand();
                ins.CommandText = """
                    INSERT INTO Products (Name, CategoryId, Price, StockQuantity, Description, ImageUrl, CreatedAt)
                    VALUES (@name, @catId, @price, @stock, @desc, @img, @created);
                    """;
                _factory.AddParam(ins, "@name", name);
                _factory.AddParam(ins, "@catId", catId);
                _factory.AddParam(ins, "@price", Convert.ToDouble(price));
                _factory.AddParam(ins, "@stock", stock);
                _factory.AddParam(ins, "@desc", desc);
                _factory.AddParam(ins, "@img", img);
                _factory.AddParam(ins, "@created", DateTime.UtcNow.ToString("O"));
                await ins.ExecuteNonQueryAsync();
            }
        }
    }

    private static string GetSqliteDdl() => """
        CREATE TABLE IF NOT EXISTS Users (
            UserId INTEGER PRIMARY KEY AUTOINCREMENT,
            FullName TEXT NOT NULL,
            Email TEXT NOT NULL UNIQUE,
            PasswordHash TEXT NOT NULL,
            Role TEXT NOT NULL DEFAULT 'Customer',
            Address TEXT NULL,
            City TEXT NULL,
            PostalCode TEXT NULL,
            Phone TEXT NULL,
            CreatedAt TEXT NOT NULL
        );

        CREATE TABLE IF NOT EXISTS Categories (
            CategoryId INTEGER PRIMARY KEY AUTOINCREMENT,
            CategoryName TEXT NOT NULL UNIQUE,
            Description TEXT NULL,
            ColorBadge TEXT NOT NULL DEFAULT 'primary'
        );

        CREATE TABLE IF NOT EXISTS Products (
            ProductId INTEGER PRIMARY KEY AUTOINCREMENT,
            Name TEXT NOT NULL,
            CategoryId INTEGER NOT NULL REFERENCES Categories(CategoryId),
            Price REAL NOT NULL,
            StockQuantity INTEGER NOT NULL,
            Description TEXT NULL,
            ImageUrl TEXT NULL,
            CreatedAt TEXT NOT NULL,
            UpdatedAt TEXT NULL
        );

        CREATE TABLE IF NOT EXISTS CartItems (
            CartItemId INTEGER PRIMARY KEY AUTOINCREMENT,
            UserId INTEGER NOT NULL REFERENCES Users(UserId) ON DELETE CASCADE,
            ProductId INTEGER NOT NULL REFERENCES Products(ProductId) ON DELETE CASCADE,
            Quantity INTEGER NOT NULL DEFAULT 1
        );

        CREATE TABLE IF NOT EXISTS Orders (
            OrderId INTEGER PRIMARY KEY AUTOINCREMENT,
            UserId INTEGER NOT NULL REFERENCES Users(UserId),
            CustomerName TEXT NOT NULL,
            CustomerEmail TEXT NOT NULL,
            OrderDate TEXT NOT NULL,
            TotalAmount REAL NOT NULL,
            Status TEXT NOT NULL DEFAULT 'Pending',
            PaymentMethod TEXT NOT NULL,
            ShippingAddress TEXT NOT NULL,
            City TEXT NOT NULL,
            PostalCode TEXT NULL,
            Phone TEXT NOT NULL,
            Notes TEXT NULL
        );

        CREATE TABLE IF NOT EXISTS OrderItems (
            OrderItemId INTEGER PRIMARY KEY AUTOINCREMENT,
            OrderId INTEGER NOT NULL REFERENCES Orders(OrderId) ON DELETE CASCADE,
            ProductId INTEGER NOT NULL REFERENCES Products(ProductId),
            ProductName TEXT NOT NULL,
            UnitPrice REAL NOT NULL,
            Quantity INTEGER NOT NULL,
            SubTotal REAL NOT NULL,
            ImageUrl TEXT NULL
        );
        """;

    private static string GetSqlServerDdl() => """
        IF OBJECT_ID('dbo.Users', 'U') IS NULL
        CREATE TABLE dbo.Users (
            UserId INT IDENTITY(1,1) PRIMARY KEY,
            FullName NVARCHAR(120) NOT NULL,
            Email NVARCHAR(160) NOT NULL UNIQUE,
            PasswordHash NVARCHAR(256) NOT NULL,
            Role NVARCHAR(40) NOT NULL DEFAULT 'Customer',
            Address NVARCHAR(250) NULL,
            City NVARCHAR(100) NULL,
            PostalCode NVARCHAR(20) NULL,
            Phone NVARCHAR(30) NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
        );
        IF OBJECT_ID('dbo.Categories', 'U') IS NULL
        CREATE TABLE dbo.Categories (
            CategoryId INT IDENTITY(1,1) PRIMARY KEY,
            CategoryName NVARCHAR(100) NOT NULL UNIQUE,
            Description NVARCHAR(250) NULL,
            ColorBadge NVARCHAR(30) NOT NULL DEFAULT 'primary'
        );
        IF OBJECT_ID('dbo.Products', 'U') IS NULL
        CREATE TABLE dbo.Products (
            ProductId INT IDENTITY(1,1) PRIMARY KEY,
            Name NVARCHAR(150) NOT NULL,
            CategoryId INT NOT NULL FOREIGN KEY REFERENCES dbo.Categories(CategoryId),
            Price DECIMAL(18,2) NOT NULL,
            StockQuantity INT NOT NULL,
            Description NVARCHAR(2000) NULL,
            ImageUrl NVARCHAR(400) NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            UpdatedAt DATETIME2 NULL
        );
        IF OBJECT_ID('dbo.CartItems', 'U') IS NULL
        CREATE TABLE dbo.CartItems (
            CartItemId INT IDENTITY(1,1) PRIMARY KEY,
            UserId INT NOT NULL FOREIGN KEY REFERENCES dbo.Users(UserId) ON DELETE CASCADE,
            ProductId INT NOT NULL FOREIGN KEY REFERENCES dbo.Products(ProductId) ON DELETE CASCADE,
            Quantity INT NOT NULL DEFAULT 1
        );
        IF OBJECT_ID('dbo.Orders', 'U') IS NULL
        CREATE TABLE dbo.Orders (
            OrderId INT IDENTITY(1,1) PRIMARY KEY,
            UserId INT NOT NULL FOREIGN KEY REFERENCES dbo.Users(UserId),
            CustomerName NVARCHAR(120) NOT NULL,
            CustomerEmail NVARCHAR(160) NOT NULL,
            OrderDate DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            TotalAmount DECIMAL(18,2) NOT NULL,
            Status NVARCHAR(40) NOT NULL DEFAULT 'Pending',
            PaymentMethod NVARCHAR(60) NOT NULL,
            ShippingAddress NVARCHAR(250) NOT NULL,
            City NVARCHAR(100) NOT NULL,
            PostalCode NVARCHAR(20) NULL,
            Phone NVARCHAR(30) NOT NULL,
            Notes NVARCHAR(500) NULL
        );
        IF OBJECT_ID('dbo.OrderItems', 'U') IS NULL
        CREATE TABLE dbo.OrderItems (
            OrderItemId INT IDENTITY(1,1) PRIMARY KEY,
            OrderId INT NOT NULL FOREIGN KEY REFERENCES dbo.Orders(OrderId) ON DELETE CASCADE,
            ProductId INT NOT NULL FOREIGN KEY REFERENCES dbo.Products(ProductId),
            ProductName NVARCHAR(150) NOT NULL,
            UnitPrice DECIMAL(18,2) NOT NULL,
            Quantity INT NOT NULL,
            SubTotal DECIMAL(18,2) NOT NULL,
            ImageUrl NVARCHAR(400) NULL
        );
        """;
}
