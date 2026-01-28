
using Microsoft.Data.SqlClient;
using System.Data;

namespace clsExamen.Data;

public class Datos : IDatos
{
    private SqlConnection? _sqlConn = null;
    private DataError? _dataError = null;
    private int _timeOutInMinutes;
    private int _maxNumberOfAttempts;
    private int _sleepTimeInMinutes;
    private bool disposedValue;

    public string? ConnectionString { get; }

    public Datos(string? connectionString)
    {
        string strConn = connectionString ?? SetConnectionString();
        _sqlConn = new SqlConnection(strConn);
        ConnectionString = strConn;
        _timeOutInMinutes = 5;
        _maxNumberOfAttempts = 3;
        _sleepTimeInMinutes = 2;
    }

    private string SetConnectionString()
    {
        string connectionString = "";
        string userName = "";
        string password = "";
        string serverName = "(LocalDB)\\LocalInstance";
        string databaseName = "BdiExamen";
        bool isTrustedConnection = true;

        if (isTrustedConnection)
        {
            connectionString = "server=" + serverName + ";database=" + databaseName + ";Integrated Security=SSPI;";
        }
        else
        {
            connectionString = "server=" + serverName + ";database=" + databaseName + ";UID=" + userName + ";password=" + password + ";";
        }
        return connectionString;
    }

    public DataError AbrirConexion()
    {
        _dataError = null;
        try
        {
            if (_sqlConn.State != ConnectionState.Open) _sqlConn.Open();
            _dataError = new DataError(string.Empty); 
        }
        catch (Exception ex)
        {
            _dataError = new DataError(ex.Message);
        }
        return _dataError;
    }

    public DataError CerrarConexion()
    {
        _dataError = null;
        try
        {
            if (_sqlConn.State != ConnectionState.Closed) _sqlConn.Close();
            _dataError = new DataError(string.Empty);
        }
        catch (Exception ex)
        {
            _dataError = new DataError(ex.Message);
        }
        return _dataError;
    }

    public DataError AbrirConexion(SqlConnection pConn)
    {
        try
        {
            if (pConn.State != ConnectionState.Open) pConn.Open();
            _dataError = new DataError(string.Empty);
        }
        catch (Exception ex)
        {
            _dataError = new DataError(ex.Message);
        }
        return _dataError;
    }

    public DataError CerrarConexion(SqlConnection pConn)
    {
        try
        {
            if (pConn.State != ConnectionState.Closed) pConn.Close();
            _dataError = new DataError(string.Empty);
        }
        catch (Exception ex)
        {
            _dataError = new DataError(ex.Message);
        }
        return _dataError;
    }

    public bool PruebaConexion()
    {
        AbrirConexion();
        var resultado = (_sqlConn.State == ConnectionState.Open);
        CerrarConexion();
        return resultado;
    }

    public bool PruebaConexion(SqlConnection pConn)
    {
        AbrirConexion(pConn);
        var resultado = (pConn.State == ConnectionState.Open);
        CerrarConexion(pConn);
        return resultado;
    }

    public void EjecutarSP(string storedProcedureName, List<SqlParameter>? parameterList = null)
    {
        List<SqlParameter> paramLst = new List<SqlParameter>();
        if (parameterList != null)
        {
            paramLst = parameterList;
        }
        ExecuteSp(storedProcedureName, false, paramLst);
    }

    public void EjecutarSP(SqlCommand cmd) => ExecuteSp(cmd, false);

    public void EjecutarSP(string storedProcedureName) => EjecutarSP(storedProcedureName, null);

    public DataTable TablaSP(string storedProcedureName, List<SqlParameter>? parameterList = null)
    {
        List<SqlParameter> paramLst = new List<SqlParameter>();
        if (parameterList != null)
        {
            paramLst = parameterList;
        }

        var dtResult = new DataTable();
        dtResult = ExecuteSp(storedProcedureName, true, paramLst);
        return dtResult;
    }

    public DataTable TablaSP(SqlCommand cmd) => ExecuteSp(cmd, true);


    public DataTable TablaSP(string storedProcedureName) => TablaSP(storedProcedureName, null);


    private DataTable ExecuteSp(SqlCommand cmd, bool isWaitingResultSet)
    {
        DataTable dtResults = null;
        dtResults = new DataTable();
        for (int attemptCount = 1; attemptCount <= _maxNumberOfAttempts; attemptCount++)
        {
            if (AttemptToExecuteSp(cmd, isWaitingResultSet, out dtResults))
            {
                break;
            }
            else
            {
                if (attemptCount == _maxNumberOfAttempts)
                {
                    string errorStr = "Unable to execute Stored Procedure: " + cmd.CommandText + " after <" + _maxNumberOfAttempts + "> tries, so quit processing.";
                    throw new Exception(errorStr);
                }
                else
                {
                    Thread.Sleep(_sleepTimeInMinutes * 60 * 1000);
                }
            }
        }

        return dtResults;
    }

    private DataTable ExecuteSp(string storedProcedureName, bool isWaitingResultSet, List<SqlParameter>? parameterList = null)
    {
        DataTable dtResults = null;
        dtResults = new DataTable();
        for (int attemptCount = 1; attemptCount <= _maxNumberOfAttempts; attemptCount++)
        {
            List<SqlParameter> paramLst = new List<SqlParameter>();
            if (parameterList != null)
            {
                paramLst = parameterList;
            }
            if (AttemptToExecuteSp(storedProcedureName, isWaitingResultSet, out dtResults, paramLst))
            {
                break;
            }
            else
            {
                if (attemptCount == _maxNumberOfAttempts)
                {
                    string errorStr = "Unable to execute Stored Procedure: " + storedProcedureName + " after <" + _maxNumberOfAttempts + "> tries, so quit processing.";
                    throw new Exception(errorStr);
                }
                else
                {
                    Thread.Sleep(_sleepTimeInMinutes * 60 * 1000);
                }
            }
        }

        return dtResults;
    }
    private bool AttemptToExecuteSp(SqlCommand cmd, bool isWaitingResultSet, out DataTable dtResults)
    {
        bool isExecuted = false;
        dtResults = null;
        SqlDataAdapter da = new SqlDataAdapter();
        try
        {
            da.SelectCommand = cmd;
            dtResults = new DataTable();
            _sqlConn.Open();
            da.Fill(dtResults);
            if (!isWaitingResultSet)
            {
                dtResults = null;
            }
            isExecuted = true;
        }
        catch (Exception ex)
        {
            if (ex.Message.IndexOf("Resource limit was reached", 0, StringComparison.Ordinal) > -1)
            {
                isExecuted = false;
            }
            else
            {
                if (ex.Message.IndexOf("The timeout period elapsed", 0, StringComparison.Ordinal) > -1)
                {
                    isExecuted = false;
                }
                else
                {
                    throw;
                }
            }
        }
        finally
        {
            if (_sqlConn.State == ConnectionState.Open)
            {
                _sqlConn.Close();
            }
            if (cmd != null)
            {
                cmd.Parameters.Clear();
                cmd.Dispose();
                cmd = null;
            }
            if (da != null)
            {
                da.Dispose();
                da = null;
            }
        }
        return isExecuted;
    }

    private bool AttemptToExecuteSp(string storedProcedureName, bool isWaitingResultSet, out DataTable dtResults, List<SqlParameter> parameterList = null)
    {
        bool isExecuted = false;
        dtResults = null;
        SqlCommand cmd = null;
        SqlDataAdapter da = new SqlDataAdapter();
        List<SqlParameter> paramLst = new List<SqlParameter>();
        if (parameterList != null)
        {
            paramLst = parameterList;
        }
        try
        {
            cmd = new SqlCommand(storedProcedureName, _sqlConn)
            {
                CommandTimeout = _timeOutInMinutes * 60,
                CommandType = CommandType.StoredProcedure
            };
            if (paramLst != null && paramLst.Count > 0)
            {
                foreach (SqlParameter param in paramLst)
                {
                    cmd.Parameters.Add(param);
                }
            }
            da.SelectCommand = cmd;
            dtResults = new DataTable();
            //_sqlConn.Open();
            da.Fill(dtResults);
            if (!isWaitingResultSet)
            {
                dtResults = null;
            }
            isExecuted = true;
        }
        catch (Exception ex)
        {
            if (ex.Message.IndexOf("Resource limit was reached", 0, StringComparison.Ordinal) > -1)
            {
                isExecuted = false;
            }
            else
            {
                if (ex.Message.IndexOf("The timeout period elapsed", 0, StringComparison.Ordinal) > -1)
                {
                    isExecuted = false;
                }
                else
                {
                    throw;
                }
            }
        }
        finally
        {
            if (_sqlConn.State == ConnectionState.Open)
            {
                _sqlConn.Close();
            }
            if (cmd != null)
            {
                cmd.Parameters.Clear();
                cmd.Dispose();
                cmd = null;
            }
            if (da != null)
            {
                da.Dispose();
                da = null;
            }
            if (paramLst != null)
            {
                paramLst = null;
            }
        }
        return isExecuted;
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!disposedValue)
        {
            if (disposing)
            {
               if(_sqlConn != null)
                {
                    _sqlConn.Dispose();
                    _sqlConn = null;
                }
            }

            // TODO: liberar los recursos no administrados (objetos no administrados) y reemplazar el finalizador
            // TODO: establecer los campos grandes como NULL
            disposedValue = true;
        }
    }

    // // TODO: reemplazar el finalizador solo si "Dispose(bool disposing)" tiene código para liberar los recursos no administrados
    // ~Datos()
    // {
    //     // No cambie este código. Coloque el código de limpieza en el método "Dispose(bool disposing)".
    //     Dispose(disposing: false);
    // }

    public void Dispose()
    {
        // No cambie este código. Coloque el código de limpieza en el método "Dispose(bool disposing)".
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }
}
