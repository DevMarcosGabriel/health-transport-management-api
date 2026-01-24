using health_transport_management.api.Domain.Enums;

namespace health_transport_management.api.Domain.Entities;

public class SolicitacaoTransporte
{
    public int Id { get; set; }

    public int PacienteId { get; set; }
    public Paciente Paciente { get; set; } = null!;

    public int UnidadeOrigemId { get; set; }
    public Pessoa UnidadeOrigem { get; set; } = null!;

    public int UnidadeDestinoId { get; set; }
    public Pessoa UnidadeDestino { get; set; } = null!;

    public DateTime DataSolicitacao { get; set; }

    public DateTime DataAtendimento { get; set; }

    public DateTime? DataRetorno { get; set; }

    public bool NecessitaAcompanhante { get; set; }

    public StatusSolicitacaoTransporte Status { get; set; }

    public string? Observacao { get; set; }
}
