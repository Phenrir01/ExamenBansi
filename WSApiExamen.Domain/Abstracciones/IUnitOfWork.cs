
namespace WSApiExamen.Domain.Abstracciones;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
