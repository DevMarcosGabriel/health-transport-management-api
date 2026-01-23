namespace health_transport_management.api.Domain.Entities;

public class Uf
{
    public int Id { get; set; }
    public string Nome { get; set; } = null!;
    public string Sigla { get; set; } = null!;
    public bool Ativo { get; set; }

    public ICollection<Municipio> Municipios { get; set; } = new List<Municipio>();
}
