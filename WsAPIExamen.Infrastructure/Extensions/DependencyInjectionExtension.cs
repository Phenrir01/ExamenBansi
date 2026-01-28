using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WsAPIExamen.Application.Abstracciones;
using WsAPIExamen.Infrastructure.Abstracciones;
using WsAPIExamen.Infrastructure.Repositorios;
using WSApiExamen.Domain.Abstracciones;
using WSApiExamen.Domain.Examen;

namespace WsAPIExamen.Infrastructure.Extensions;

public static class DependencyInjectionExtension
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        string? connectionString = configuration.GetConnectionString("Database")
            ?? throw new ArgumentNullException("Cadena de conexión 'Database' no encontrada.");

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString)
        );

        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<ApplicationDbContext>());

        services.AddSingleton<ISqlConnectionFactory>(
                _ => new SqlConnectionFactory(connectionString)
            );

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<ApplicationDbContext>());

        services.AddScoped<IExamenRepository, ExamenRepository>();

        return services;
    }
}
