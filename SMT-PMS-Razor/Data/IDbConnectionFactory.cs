using System.Data.Common;

namespace AxovionPMS.Data;

public interface IDbConnectionFactory
{
    bool IsSqlServer { get; }
    string ConnectionString { get; }
    DbConnection CreateConnection();
    Task<DbConnection> CreateOpenConnectionAsync();
    string LastInsertIdSql();
    void AddParam(DbCommand command, string name, object? value);
}
