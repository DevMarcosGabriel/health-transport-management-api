using health_transport_management.api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace health_transport_management.api.Infrastructure.Persistence.Configurations;

public class PacienteConfiguration : IEntityTypeConfiguration<Paciente>
{
    public void Configure(EntityTypeBuilder<Paciente> entity)
    {
        entity.Property(e => e.Id)
              .ValueGeneratedOnAdd();

        entity.Property(e => e.DataNascimento)
              .IsRequired();

        entity.Property(e => e.CNS)
              .HasMaxLength(20);
    }
}
