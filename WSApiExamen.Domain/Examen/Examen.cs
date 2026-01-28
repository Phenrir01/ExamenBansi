using WSApiExamen.Domain.Abstracciones;

namespace WSApiExamen.Domain.Examen;

public class Examen : Entity
{
    public string? Nombre { get; private set; }
    public string? Descripcion { get; private set; }

    private Examen()
    {

    }

    private Examen(int? id, string? nombre, string?  descripcion) : base(id)
    {
        Nombre = nombre;
        Descripcion = descripcion;
    }

    public Result<Examen> Create(int? id, string? nombre, string?  descripcion)
    {
        var examen = new Examen(id, nombre, descripcion);
        return Result.Success(examen);
    }

    public Result<Examen> Create(string? nombre, string? descripcion)
    {
        var examen = new Examen(null, nombre, descripcion);
        return Result.Success(examen);
    }

}
