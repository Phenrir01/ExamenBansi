using Azure;
using Microsoft.Data.SqlClient;
using System.Buffers.Text;
using System.Data;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;


namespace clsExamen.Data;

public class AccesoDatos : IAccesoDatos
{
    private bool disposedValue;
    public AccesoDatos()
    {
    }

    public ResponseDTO ActualizarExamen(ExamenDTO examen)
    {
        DataTable dataResult = new DataTable();
        ResponseDTO response = new ResponseDTO();
        try
        {
            if (examen != null)
            {
                using (IDatos datos = new Datos(null))
                {
                    datos.AbrirConexion();
                    List<SqlParameter> listaParams = new List<SqlParameter>();
                    SqlParameter param = new SqlParameter("@Id", examen.IdExamen);
                    listaParams.Add(param);
                    param = new SqlParameter("@Nombre", examen.Nombre);
                    listaParams.Add(param);
                    param = new SqlParameter("@Descripcion", examen.Descripcion);
                    listaParams.Add(param);
                    dataResult = datos.TablaSP("spActualizar", listaParams);
                    datos.CerrarConexion();
                }
                if (dataResult != null)
                {
                    response.Exito = true;
                    response.CodigoRetorno = dataResult.Rows[0].Field<string>(0);
                    response.MensajeRetorno = dataResult.Rows[0].Field<string>(1);
                }
                else
                {
                    response.Exito = false;
                    response.CodigoRetorno = "500";
                    response.MensajeRetorno = "Error al intentar obtener la respuesta de la BD.\r\nLos códigos de retorno no existen.";
                }
            }
        }
        catch(Exception ex)
        {
            response.Exito = false;
            response.CodigoRetorno = "500";
            response.MensajeRetorno = $"Error al intentar obtener la respuesta de la BD.\r\n{ex.Message}";
        }

        return response;
    }

    public ResponseDTO AgregarExamen(ExamenDTO examen)
    {
        DataTable dataResult = new DataTable();
        ResponseDTO response = new ResponseDTO();
        try
        {
            if (examen != null)
            {
                using (IDatos datos = new Datos(null))
                {
                    datos.AbrirConexion();
                    List<SqlParameter> listaParams = new List<SqlParameter>();
                    SqlParameter param = new SqlParameter("@Nombre", examen.Nombre);
                    listaParams.Add(param);
                    param = new SqlParameter("@Descripcion", examen.Descripcion);
                    listaParams.Add(param);
                    dataResult = datos.TablaSP("spAgregar", listaParams);
                    datos.CerrarConexion();
                }
                if(dataResult != null)
                {
                    response.Exito = true;
                    response.CodigoRetorno = dataResult.Rows[0].Field<string>(0);
                    response.MensajeRetorno = dataResult.Rows[0].Field<string>(1);
                }
                else
                {
                    response.Exito = false;
                    response.CodigoRetorno = "500";
                    response.MensajeRetorno = "Error al intentar obtener la respuesta de la BD.\r\nLos códigos de retorno no existen.";
                }
            }
        }
        catch (Exception ex)
        {
            response.Exito = false;
            response.CodigoRetorno = "500";
            response.MensajeRetorno = $"Error al intentar obtener la respuesta de la BD.\r\n{ex.Message}";
        }

        return response;
    }

    public DataTable ConsultarExamen(ExamenDTO examen)
    {
        DataTable result = new DataTable();
        try
        {
            if (examen != null)
            {
                using (IDatos datos = new Datos(null))
                {
                    datos.AbrirConexion();
                    List<SqlParameter> listaParams = new List<SqlParameter>();
                    SqlParameter param = new SqlParameter("@Id", examen.IdExamen);
                    listaParams.Add(param);
                    param = new SqlParameter("@Nombre", examen.Nombre);
                    listaParams.Add(param);
                    param = new SqlParameter("@Descripcion", examen.Descripcion);
                    listaParams.Add(param);
                    result = datos.TablaSP("spConsultar", listaParams);
                    datos.CerrarConexion();
                }
            }
        }
        catch (Exception ex)
        {
            result = null;
        }

        return result;
    }


    public ResponseDTO EliminarExamen(int id)
    {
        DataTable dataResult = new DataTable();
        ResponseDTO response = new ResponseDTO();
        try
        {
            if (id > 0)
            {
                using (IDatos datos = new Datos(null))
                {
                    datos.AbrirConexion();
                    List<SqlParameter> listaParams = new List<SqlParameter>();
                    SqlParameter param = new SqlParameter("@Id", id);
                    listaParams.Add(param);
                    dataResult = datos.TablaSP("spEliminar", listaParams);
                    datos.CerrarConexion();
                }
                if (dataResult != null)
                {
                    response.Exito = true;
                    response.CodigoRetorno = dataResult.Rows[0].Field<string>(0);
                    response.MensajeRetorno = dataResult.Rows[0].Field<string>(1);
                }
                else
                {
                    response.Exito = false;
                    response.CodigoRetorno = "500";
                    response.MensajeRetorno = "Error al intentar obtener la respuesta de la BD.\r\nLos códigos de retorno no existen.";
                }
            }
        }
        catch (Exception ex)
        {
            response.Exito = false;
            response.CodigoRetorno = "500";
            response.MensajeRetorno = $"Error al intentar obtener la respuesta de la BD.\r\n{ex.Message}";
        }

        return response;
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!disposedValue)
        {
            if (disposing)
            {
                // TODO: eliminar el estado administrado (objetos administrados)
            }

            // TODO: liberar los recursos no administrados (objetos no administrados) y reemplazar el finalizador
            // TODO: establecer los campos grandes como NULL
            disposedValue = true;
        }
    }

    // // TODO: reemplazar el finalizador solo si "Dispose(bool disposing)" tiene código para liberar los recursos no administrados
    // ~AccesoDatos()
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
