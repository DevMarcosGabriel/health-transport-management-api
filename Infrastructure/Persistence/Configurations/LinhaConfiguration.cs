using health_transport_management.api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace health_transport_management.api.Infrastructure.Persistence.Configurations
{
    public class LinhaConfiguration : IEntityTypeConfiguration<Linha>
    {
        public void Configure(EntityTypeBuilder<Linha> entity)
        {
            entity.Property(e => e.Id).ValueGeneratedOnAdd();

            entity.Property(e => e.Nome)
                  .IsRequired()
                  .HasMaxLength(150);

            entity.HasOne(e => e.MunicipioOrigem)
                  .WithMany()
                  .HasForeignKey(e => e.MunicipioOrigemId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.MunicipioDestino)
                  .WithMany()
                  .HasForeignKey(e => e.MunicipioDestinoId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => new { e.MunicipioOrigemId, e.MunicipioDestinoId });
        }
    }

}
