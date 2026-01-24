using health_transport_management.api.Domain.Enums;

namespace health_transport_management.api.Domain.Entities;

public class Pessoa
{
    public int Id { get; set; }

    public string Nome { get; set; } = null!;

    public TipoPessoa TipoPessoa { get; set; }

    // CPF, CNS ou CNPJ (dependendo do tipo)
    public string DocumentoPrincipal { get; set; } = null!;

    public int MunicipioId { get; set; }
    public Municipio Municipio { get; set; } = null!;

    public bool Ativo { get; set; }

    // Navegação
    public Paciente? Paciente { get; set; }
}
