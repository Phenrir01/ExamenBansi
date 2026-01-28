using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WSApiExamen.Domain.Examen;

namespace WsAPIExamen.Infrastructure.Configurations;

public class ExamenConfiguration : IEntityTypeConfiguration<Examen>
{
    public void Configure(EntityTypeBuilder<Examen> builder)
    {
        builder.ToTable("tblExamen");
        builder.HasKey("IdExamen");

        builder.Property(u => u.Nombre)
            .HasMaxLength(255);

        builder.Property(u => u.Descripcion)
            .HasMaxLength(255);

        builder.Property<uint>("version").IsRowVersion();
    }
}
