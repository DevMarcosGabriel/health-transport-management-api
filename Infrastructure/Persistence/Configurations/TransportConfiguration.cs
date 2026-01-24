using health_transport_management.api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace health_transport_management.api.Infrastructure.Persistence.Configurations;

public class TransporteConfiguration : IEntityTypeConfiguration<Transporte>
{
    public void Configure(EntityTypeBuilder<Transporte> entity)
    {
        entity.Property(e => e.Id)
              .ValueGeneratedOnAdd();

        entity.HasIndex(e => e.Placa)
              .IsUnique();

        entity.Property(e => e.Placa)
              .IsRequired()
              .HasMaxLength(10);

        entity.Property(e => e.MarcaModelo)
              .IsRequired()
              .HasMaxLength(100);

        entity.Property(e => e.Identificacao)
              .IsRequired()
              .HasMaxLength(100);

        entity.HasOne(e => e.TipoTransporte)
              .WithMany(t => t.Transportes)
              .HasForeignKey(e => e.TipoTransporteId);

        entity.HasOne(e => e.CorPredominante)
              .WithMany(c => c.Transportes)
              .HasForeignKey(e => e.CorPredominanteId);
    }
}
