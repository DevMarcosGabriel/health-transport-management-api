namespace health_transport_management.api.Domain.Entities;

public class Linha
{
    public int Id { get; set; }
    public string Nome { get; set; } = null!;

    public int MunicipioOrigemId { get; set; }
    public Municipio MunicipioOrigem { get; set; } = null!;

    public int MunicipioDestinoId { get; set; }
    public Municipio MunicipioDestino { get; set; } = null!;

    public int DuracaoViagemHoras { get; set; }
    public int DistanciaKm { get; set; }
    public string DescricaoRoteiro { get; set; } = null!;

    public bool Ativa { get; set; }
}
