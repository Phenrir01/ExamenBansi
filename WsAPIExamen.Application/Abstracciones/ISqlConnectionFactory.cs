using System.Data;

namespace WsAPIExamen.Application.Abstracciones;

public interface ISqlConnectionFactory
{
    IDbConnection CreateConnection();
}
