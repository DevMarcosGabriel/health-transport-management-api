namespace health_transport_management.api.Domain.Entities;

public class Motorista
{
    public int Id { get; set; }
    public string Nome { get; set; } = null!;
    public bool Ativo { get; set; }

    public ICollection<Escala> Escalas { get; set; } = new List<Escala>();
}
