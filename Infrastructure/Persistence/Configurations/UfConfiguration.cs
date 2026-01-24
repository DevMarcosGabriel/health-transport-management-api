using health_transport_management.api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace health_transport_management.api.Infrastructure.Persistence.Configurations
{
    public class UfConfiguration : IEntityTypeConfiguration<Uf>
    {
        public void Configure(EntityTypeBuilder<Uf> entity)
        {
            entity.Property(e => e.Id).ValueGeneratedOnAdd();

            entity.HasIndex(e => e.Sigla).IsUnique();

            entity.Property(e => e.Nome)
                  .IsRequired()
                  .HasMaxLength(50);

            entity.Property(e => e.Sigla)
                  .IsRequired()
                  .HasMaxLength(2);
        }
    }

}
