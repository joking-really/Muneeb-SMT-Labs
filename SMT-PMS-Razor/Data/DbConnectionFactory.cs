using System.Data.Common;
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;

namespace AxovionPMS.Data;

public sealed class DbConnectionFactory : IDbConnectionFactory
{
    public bool IsSqlServer { get; }
    public string ConnectionString { get; }

    public DbConnectionFactory(IConfiguration configuration, IWebHostEnvironment env)
    {
        var provider = configuration["Database:Provider"] ?? "Sqlite";
        IsSqlServer = string.Equals(provider, "SqlServer", StringComparison.OrdinalIgnoreCase);

        if (IsSqlServer)
        {
            ConnectionString = configuration.GetConnectionString("SqlServerConnection")
                ?? "Server=(localdb)\\MSSQLLocalDB;Database=AxovionPMS;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";
        }
        else
        {
            var rawSqlite = configuration.GetConnectionString("SqliteConnection") ?? "Data Source=App_Data/axovion_pms.db";
            var builder = new SqliteConnectionStringBuilder(rawSqlite);
            if (!Path.IsPathRooted(builder.DataSource))
            {
                builder.DataSource = Path.Combine(env.ContentRootPath, builder.DataSource);
            }
            Directory.CreateDirectory(Path.GetDirectoryName(builder.DataSource)!);
            ConnectionString = builder.ToString();
        }
    }

    public DbConnection CreateConnection()
        => IsSqlServer ? new SqlConnection(ConnectionString) : new SqliteConnection(ConnectionString);

    public async Task<DbConnection> CreateOpenConnectionAsync()
    {
        var conn = CreateConnection();
        await conn.OpenAsync();
        if (!IsSqlServer)
        {
            using var pragma = conn.CreateCommand();
            pragma.CommandText = "PRAGMA foreign_keys = ON;";
            await pragma.ExecuteNonQueryAsync();
        }
        return conn;
    }

    public string LastInsertIdSql()
        => IsSqlServer ? "SELECT CAST(SCOPE_IDENTITY() AS INT);" : "SELECT last_insert_rowid();";

    public void AddParam(DbCommand command, string name, object? value)
    {
        var p = command.CreateParameter();
        p.ParameterName = name;
        p.Value = value ?? DBNull.Value;
        command.Parameters.Add(p);
    }
}
