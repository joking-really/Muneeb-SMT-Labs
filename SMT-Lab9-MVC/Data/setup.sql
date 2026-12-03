CREATE TABLE IF NOT EXISTS Products (
    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
    Name        TEXT NOT NULL,
    Category    TEXT NOT NULL,
    Description TEXT NOT NULL DEFAULT '',
    Price       REAL NOT NULL CHECK (Price >= 0),
    Stock       INTEGER NOT NULL CHECK (Stock >= 0),
    ImagePath   TEXT NOT NULL DEFAULT ''
);

INSERT OR IGNORE INTO Products (Id, Name, Category, Description, Price, Stock) VALUES
    (1, 'Axovion Creator Book 15', 'Laptops', 'Featherweight developer ultrabook tuned for full-stack Docker builds and student engineering labs.', 1149.00, 14),
    (2, 'PTUT Lab Workstation Pro', 'Desktop PCs', 'Multi-core engineering desktop configured for local LLM quantization, CAD, and simulation workloads.', 1599.00, 6),
    (3, 'Keychron Q1 Mechanical Board', 'Accessories', 'Gasket-mount programmable aluminum mechanical keyboard with tactile switches.', 179.00, 22),
    (4, '4K Color-Accurate Studio Display', 'Monitors', '27-inch IPS 4K reference display with single-cable 90W USB-C power delivery.', 489.00, 9),
    (5, 'Ergonomic Vertical Pro Mouse', 'Accessories', 'Dual-mode wireless precision mouse engineered for long coding sessions.', 49.50, 35),
    (6, 'Thunderbolt 4 Pro Dock', 'Accessories', '11-port aluminum workstation dock supporting dual 4K monitors and 2.5Gb Ethernet.', 219.00, 11);
