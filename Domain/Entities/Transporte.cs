using health_transport_management.api.Domain.Enums;

namespace health_transport_management.api.Domain.Entities;

public class Transporte
{
    public int Id { get; set; }
    public string Placa { get; set; } = null!;
    public int AnoFabricacao { get; set; }
    public string MarcaModelo { get; set; } = null!;
    public string Identificacao { get; set; } = null!;

    public int TipoTransporteId { get; set; }
    public TipoTransporte TipoTransporte { get; set; } = null!;

    public int CorPredominanteId { get; set; }
    public CorPredominante CorPredominante { get; set; } = null!;

    public CategoriaTransporte Categoria { get; set; }
    public bool Ativo { get; set; }
}
