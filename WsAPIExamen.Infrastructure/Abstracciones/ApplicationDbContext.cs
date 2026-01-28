using Microsoft.EntityFrameworkCore;
using WsAPIExamen.Application.Abstracciones;
using WSApiExamen.Domain.Abstracciones;
using WSApiExamen.Domain.Examen;

namespace WsAPIExamen.Infrastructure.Abstracciones;

public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options), IUnitOfWork, IApplicationDbContext
{

    public DbSet<Examen> Examenes { get; }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var result = 0;
        try
        {
            result = await base.SaveChangesAsync(cancellationToken);
        }
        catch (Exception)
        {
            throw;
        }
        return result;
    }
}
