using health_transport_management.api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace health_transport_management.api.Infrastructure.Persistence.Configurations;

public class SolicitacaoTransporteConfiguration
    : IEntityTypeConfiguration<SolicitacaoTransporte>
{
    public void Configure(EntityTypeBuilder<SolicitacaoTransporte> entity)
    {
        entity.Property(e => e.Id)
              .ValueGeneratedOnAdd();

        entity.Property(e => e.DataSolicitacao)
              .IsRequired();

        entity.Property(e => e.DataAtendimento)
              .IsRequired();

        entity.Property(e => e.Observacao)
              .HasMaxLength(500);

        entity.HasOne(e => e.Paciente)
              .WithMany()
              .HasForeignKey(e => e.PacienteId);

        entity.HasOne(e => e.UnidadeOrigem)
              .WithMany()
              .HasForeignKey(e => e.UnidadeOrigemId)
              .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(e => e.UnidadeDestino)
              .WithMany()
              .HasForeignKey(e => e.UnidadeDestinoId)
              .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(e => new
        {
            e.PacienteId,
            e.DataAtendimento,
            e.UnidadeDestinoId
        });
    }
}
