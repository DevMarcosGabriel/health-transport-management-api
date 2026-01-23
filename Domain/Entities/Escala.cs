namespace health_transport_management.api.Domain.Entities;

public class Escala
{
    public int Id { get; set; }
    public DateOnly DataEscala { get; set; }
    public TimeOnly HoraSaida { get; set; }

    public int LinhaId { get; set; }
    public Linha Linha { get; set; } = null!;

    public int MotoristaId { get; set; }
    public Motorista Motorista { get; set; } = null!;

    public bool Ativa { get; set; }
}
