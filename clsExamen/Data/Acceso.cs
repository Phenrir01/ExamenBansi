using System.Data;

namespace clsExamen.Data;

public class Acceso : IAcceso
{
    private readonly int _selAcceso;
    private bool disposedValue;

    public Acceso(int selAcceso)
    {
        _selAcceso = selAcceso;
    }

    public ResponseDTO Actualizar(ExamenDTO examen)
    {
        ResponseDTO response = new();
        switch(_selAcceso)
        {
            case 0:
                using(IAccesoDatos data = new AccesoDatos())
                {
                    response = data.ActualizarExamen(examen);
                }
                break;
            case 1:
                using(IAccesoDatos data = new AccesoAPI())
                {
                    response = data.ActualizarExamen(examen);
                }
                break;
        }
        return response;
    }

    public ResponseDTO Agregar(ExamenDTO examen)
    {
        ResponseDTO response = new();
        switch (_selAcceso)
        {
            case 0:
                using (IAccesoDatos data = new AccesoDatos())
                {
                    response = data.AgregarExamen(examen);
                }
                break;
            case 1:
                using (IAccesoDatos data = new AccesoAPI())
                {
                    response = data.AgregarExamen(examen);
                }
                break;
        }
        return response;
    }

    public DataTable Consultar(ExamenDTO examen)
    {
        DataTable response = new();
        switch (_selAcceso)
        {
            case 0:
                using (IAccesoDatos data = new AccesoDatos())
                {
                    response = data.ConsultarExamen(examen);
                }
                break;
            case 1:
                using (IAccesoDatos data = new AccesoAPI())
                {
                    response = data.ConsultarExamen(examen);
                }
                break;
        }
        return response;
    }

    public ResponseDTO Eliminar(int id)
    {
        ResponseDTO response = new();
        switch (_selAcceso)
        {
            case 0:
                using (IAccesoDatos data = new AccesoDatos())
                {
                    response = data.EliminarExamen(id);
                }
                break;
            case 1:
                using (IAccesoDatos data = new AccesoAPI())
                {
                    response = data.EliminarExamen(id);
                }
                break;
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
    // ~Acceso()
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
