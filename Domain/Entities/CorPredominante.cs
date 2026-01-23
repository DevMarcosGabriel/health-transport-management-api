namespace health_transport_management.api.Domain.Entities;

public class CorPredominante
{
    public int Id { get; set; }
    public string Descricao { get; set; } = null!;
    public bool Ativo { get; set; }

    public ICollection<Transporte> Transportes { get; set; } = new List<Transporte>();
}
