using Azure;
using System.Data;

namespace clsExamen.Data;

public interface IAccesoDatos : IDisposable
{
    ResponseDTO AgregarExamen(ExamenDTO examen);
    ResponseDTO ActualizarExamen(ExamenDTO examen);
    ResponseDTO EliminarExamen(int id);
    DataTable ConsultarExamen(ExamenDTO examen);

}
