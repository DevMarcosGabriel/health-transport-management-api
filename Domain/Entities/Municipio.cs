namespace health_transport_management.api.Domain.Entities;

public class Municipio
{
    public int Id { get; set; }
    public string Nome { get; set; } = null!;

    public int UfId { get; set; }
    public Uf Uf { get; set; } = null!;

    public bool Ativo { get; set; }
}
