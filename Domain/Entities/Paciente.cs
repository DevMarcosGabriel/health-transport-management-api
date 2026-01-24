namespace health_transport_management.api.Domain.Entities;

public class Paciente
{
    public int Id { get; set; }

    public int PessoaId { get; set; }
    public Pessoa Pessoa { get; set; } = null!;

    public DateTime DataNascimento { get; set; }

    public string? CNS { get; set; }
}
