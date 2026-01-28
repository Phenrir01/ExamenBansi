using Microsoft.EntityFrameworkCore;
using System.Linq;
using WsAPIExamen.Infrastructure.Abstracciones;
using WSApiExamen.Domain.Abstracciones;
using WSApiExamen.Domain.Examen;


namespace WsAPIExamen.Infrastructure.Repositorios;

public abstract class Repository<T> where T : Examen
{
    protected readonly ApplicationDbContext _context;

    protected Repository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<T>?> ConsultarExamen(int? id, string? nombre, string? descripcion, CancellationToken cancellationToken = default)
    {
        var result = await _context.Set<T>()
            .Where(entity => (entity.Id == id || entity.Nombre == null || entity.Descripcion == null) && (entity.Id == null || entity.Nombre.Contains(nombre) || entity.Descripcion == null) && (entity.Id == null || entity.Nombre == null || entity.Descripcion.Contains(descripcion)))
            .ToListAsync(cancellationToken);
        return result;
    }

    public async  Task AgregarExamen(T entity, CancellationToken cancellationToken = default)
    {
        _context.Set<T>().Add(entity);
    }

    public async Task ActualizarExamen(T entity, CancellationToken cancellationToken = default)
    {
        _context.Set<Examen>().Update(entity);
    }

    public async Task EliminarExamen(int id, CancellationToken cancellationToken = default)
    {
        var examen = await ConsultarExamen(id, null, null, cancellationToken);

        _context.Set<T>().Remove(examen.FirstOrDefault());
    }
}
