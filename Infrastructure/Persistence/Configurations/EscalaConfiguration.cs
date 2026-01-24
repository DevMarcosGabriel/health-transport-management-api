using health_transport_management.api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace health_transport_management.api.Infrastructure.Persistence.Configurations
{
    public class EscalaConfiguration : IEntityTypeConfiguration<Escala>
    {
        public void Configure(EntityTypeBuilder<Escala> entity)
        {
            entity.Property(e => e.Id).ValueGeneratedOnAdd();

            entity.HasOne(e => e.Linha)
                  .WithMany()
                  .HasForeignKey(e => e.LinhaId);

            entity.HasOne(e => e.Motorista)
                  .WithMany(m => m.Escalas)
                  .HasForeignKey(e => e.MotoristaId);

            entity.HasIndex(e => new { e.LinhaId, e.DataEscala, e.HoraSaida })
                  .IsUnique();
        }
    }

}
