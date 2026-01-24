namespace health_transport_management.api.Domain.Entities;

public class AgendamentoTransporte
{
    public int Id { get; set; }

    public int SolicitacaoTransporteId { get; set; }
    public SolicitacaoTransporte SolicitacaoTransporte { get; set; } = null!;

    public int EscalaId { get; set; }
    public Escala Escala { get; set; } = null!;

    public DateTime DataAgendamento { get; set; }

    public bool Ativo { get; set; }
}
