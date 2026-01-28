using System.Data;
using Microsoft.Data.SqlClient;

namespace clsExamen.Data;

public interface IDatos : IDisposable
{
    DataError AbrirConexion();
    DataError CerrarConexion();
    DataError AbrirConexion(SqlConnection pConn);
    DataError CerrarConexion(SqlConnection pConn);
    void EjecutarSP(string StoredProcedureName, List<SqlParameter>? ParameterList = null);
    void EjecutarSP(string StoredProcedureName);
    void EjecutarSP(SqlCommand Cmd);
    DataTable TablaSP(string StoredProcedureName, List<SqlParameter>? ParameterList = null);
    DataTable TablaSP(string StoredProcedureName);
    DataTable TablaSP(SqlCommand Cmd);


}
