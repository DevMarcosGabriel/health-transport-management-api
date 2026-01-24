using health_transport_management.api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace health_transport_management.api.Infrastructure.Persistence.Configurations;

public class AgendamentoTransporteConfiguration
    : IEntityTypeConfiguration<AgendamentoTransporte>
{
    public void Configure(EntityTypeBuilder<AgendamentoTransporte> entity)
    {
        entity.Property(e => e.Id)
              .ValueGeneratedOnAdd();

        entity.Property(e => e.DataAgendamento)
              .IsRequired();

        entity.HasOne(e => e.SolicitacaoTransporte)
              .WithMany()
              .HasForeignKey(e => e.SolicitacaoTransporteId)
              .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(e => e.Escala)
              .WithMany()
              .HasForeignKey(e => e.EscalaId)
              .OnDelete(DeleteBehavior.Restrict);

        // Garante apenas UM agendamento ativo por solicitação
        entity.HasIndex(e => new { e.SolicitacaoTransporteId, e.Ativo })
              .IsUnique();
    }
}
