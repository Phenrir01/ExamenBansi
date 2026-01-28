using System.Data;

namespace clsExamen.Data;

public interface IAcceso : IDisposable
{
    ResponseDTO Agregar(ExamenDTO examen);
    ResponseDTO Actualizar(ExamenDTO examen);
    ResponseDTO Eliminar(int id);
    DataTable Consultar(ExamenDTO examen);
}
