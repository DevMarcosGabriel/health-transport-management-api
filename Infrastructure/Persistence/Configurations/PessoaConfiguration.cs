using health_transport_management.api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace health_transport_management.api.Infrastructure.Persistence.Configurations;

public class PessoaConfiguration : IEntityTypeConfiguration<Pessoa>
{
    public void Configure(EntityTypeBuilder<Pessoa> entity)
    {
        entity.Property(e => e.Id)
              .ValueGeneratedOnAdd();

        entity.Property(e => e.Nome)
              .IsRequired()
              .HasMaxLength(200);

        entity.Property(e => e.DocumentoPrincipal)
              .IsRequired()
              .HasMaxLength(20);

        entity.HasOne(e => e.Municipio)
              .WithMany()
              .HasForeignKey(e => e.MunicipioId);

        entity.HasIndex(e => e.DocumentoPrincipal)
              .IsUnique();

        entity.HasOne(e => e.Paciente)
              .WithOne(p => p.Pessoa)
              .HasForeignKey<Paciente>(p => p.PessoaId);
    }
}
