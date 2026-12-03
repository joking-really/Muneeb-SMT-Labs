-- SQLite Schema for ApexWorkstations (Muneeb's Lab 1: Razor Pages CRUD)
-- Database file: computers.db (created and seeded automatically on first run)

CREATE TABLE IF NOT EXISTS Computers (
    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
    Brand     TEXT NOT NULL,
    Model     TEXT NOT NULL,
    Processor TEXT NULL,
    Ram       TEXT NULL,
    Storage   TEXT NULL,
    Price     REAL NULL,
    Status    TEXT NULL
);
