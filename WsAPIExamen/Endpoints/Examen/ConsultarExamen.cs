using WsAPIExamen.Infrastructure.Abstracciones;
using WsAPIExamen.Infrastructure.Repositorios;
using WSApiExamen.Domain.Examen;

namespace WsAPIExamen.Endpoints.Examen
{
    internal sealed class ConsultarExamen : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("api/v1/examen/{id}/{nombre}/{descripcion}", async (int? id, string? nombre, string? descripcion, CancellationToken cancellationToken = default) =>
            {
                List<WSApiExamen.Domain.Examen.Examen?> result = new List<WSApiExamen.Domain.Examen.Examen?>();
                ApplicationDbContext context = null;
                using (IExamenRepository repo = new ExamenRepository(context))
                {
                    result = await repo.ConsultarExamen(id, nombre, descripcion, cancellationToken);
                }
                return result;
            });
        }
    }
}
