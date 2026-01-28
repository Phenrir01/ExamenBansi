namespace WSApiExamen.Domain.Examen;

public interface IExamenRepository : IDisposable
{
    Task AgregarExamen(Examen examen, CancellationToken cancellationToken = default);
    Task ActualizarExamen(Examen entity, CancellationToken cancellationToken = default);
    Task EliminarExamen(int Id, CancellationToken cancellationToken = default);
    Task<List<Examen>?> ConsultarExamen(int? id, string? nombre, string? descripcion, CancellationToken cancellationToken = default);
}
