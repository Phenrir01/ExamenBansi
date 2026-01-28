using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.Common;
using WsAPIExamen.Application.Abstracciones;

namespace WsAPIExamen.Infrastructure.Abstracciones;

internal sealed class SqlConnectionFactory : ISqlConnectionFactory
{
    private readonly string _connectionString;
    private SqlConnection connection;
    public SqlConnectionFactory(string connectionString)
    {
        _connectionString = connectionString;
        connection = new SqlConnection(_connectionString);
    }

    public IDbConnection CreateConnection()
    {
        connection.Open();
        return connection;
    }
}
