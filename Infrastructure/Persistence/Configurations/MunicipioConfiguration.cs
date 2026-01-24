using health_transport_management.api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace health_transport_management.api.Infrastructure.Persistence.Configurations
{
    public class MunicipioConfiguration : IEntityTypeConfiguration<Municipio>
    {
        public void Configure(EntityTypeBuilder<Municipio> entity)
        {
            entity.Property(e => e.Id).ValueGeneratedOnAdd();

            entity.HasIndex(e => new { e.Nome, e.UfId }).IsUnique();

            entity.Property(e => e.Nome)
                  .IsRequired()
                  .HasMaxLength(100);

            entity.HasOne(e => e.Uf)
                  .WithMany(u => u.Municipios)
                  .HasForeignKey(e => e.UfId);
        }
    }

}
