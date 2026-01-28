using WsAPIExamen.Infrastructure.Abstracciones;
using WsAPIExamen.Infrastructure.Repositorios;
using WSApiExamen.Domain.Abstracciones;
using WSApiExamen.Domain.Examen;

namespace WsAPIExamen.Endpoints.Examen;

public class EliminarExamen : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("api/v1/examen/{IdExamen}", async (int IdExamen, CancellationToken cancellationToken = default) =>
        {
            //Result<WSApiExamen.Domain.Examen.Examen> resultado = examen.Create(request.Nombre, request.Descripcion);
            ApplicationDbContext context = null;
            using (IExamenRepository repo = new ExamenRepository(context))
            {
                await repo.EliminarExamen(IdExamen, cancellationToken);
            }

        });
    }
}
