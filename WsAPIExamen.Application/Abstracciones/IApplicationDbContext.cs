using Microsoft.EntityFrameworkCore;
using WSApiExamen.Domain.Examen;

namespace WsAPIExamen.Application.Abstracciones;

public interface IApplicationDbContext
{
    DbSet<Examen> Examenes { get; }
}
