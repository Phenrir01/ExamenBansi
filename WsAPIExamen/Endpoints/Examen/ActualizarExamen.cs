using WsAPIExamen.Infrastructure.Abstracciones;
using WsAPIExamen.Infrastructure.Repositorios;
using WSApiExamen.Domain.Abstracciones;
using WSApiExamen.Domain.Examen;

namespace WsAPIExamen.Endpoints.Examen;

public class ActualizarExamen : IEndpoint
{
    public sealed class Request
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
    }

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("api/v1/examen/{IdExamen}", async (int IdExamen, Request request, CancellationToken cancellationToken = default) =>
        {
            WSApiExamen.Domain.Examen.Examen? examen = null;


            Result<WSApiExamen.Domain.Examen.Examen> resultado = examen.Create(IdExamen, request.Nombre, request.Descripcion);

            //Result<WSApiExamen.Domain.Examen.Examen> resultado = examen.Create(request.Nombre, request.Descripcion);
            ApplicationDbContext context = null;
            using (IExamenRepository repo = new ExamenRepository(context))
            {
                await repo.ActualizarExamen(IdExamen, resultado.Value, cancellationToken);
            }

        });
    }
}

