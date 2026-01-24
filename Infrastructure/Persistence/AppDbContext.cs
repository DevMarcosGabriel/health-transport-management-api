using health_transport_management.api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace health_transport_management.api.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Transporte> Transportes => Set<Transporte>();
    public DbSet<TipoTransporte> TiposTransporte => Set<TipoTransporte>();
    public DbSet<CorPredominante> CoresPredominantes => Set<CorPredominante>();

    public DbSet<Uf> Ufs => Set<Uf>();
    public DbSet<Municipio> Municipios => Set<Municipio>();
    public DbSet<Linha> Linhas => Set<Linha>();

    public DbSet<Motorista> Motoristas => Set<Motorista>();
    public DbSet<Escala> Escalas => Set<Escala>();
    public DbSet<Pessoa> Pessoas => Set<Pessoa>();
    public DbSet<Paciente> Pacientes => Set<Paciente>();
    public DbSet<SolicitacaoTransporte> SolicitacoesTransporte => Set<SolicitacaoTransporte>();
    public DbSet<AgendamentoTransporte> AgendamentosTransporte => Set<AgendamentoTransporte>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AppDbContext).Assembly
        );

        SeedData(modelBuilder);
    }

/*
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureTransporte(modelBuilder);
        ConfigureLinha(modelBuilder);
        ConfigureEscala(modelBuilder);
        ConfigureMunicipio(modelBuilder);

        SeedData(modelBuilder);
    }
*/

    private static void SeedData(ModelBuilder modelBuilder)
    {
        var ufBa = new Uf
        {
            Id = 1,
            Nome = "Bahia",
            Sigla = "BA",
            Ativo = true
        };

        modelBuilder.Entity<Uf>().HasData(ufBa);

        modelBuilder.Entity<Municipio>().HasData(
            new Municipio
            {
                Id = 1,
                Nome = "Ilhéus",
                UfId = ufBa.Id,
                Ativo = true
            },
            new Municipio
            {
                Id = 2,
                Nome = "Salvador",
                UfId = ufBa.Id,
                Ativo = true
            },
            new Municipio
            {
                Id = 3,
                Nome = "Teixeira de Freitas",
                UfId = ufBa.Id,
                Ativo = true
            },
            new Municipio
            {
                Id = 4,
                Nome = "Juazeiro",
                UfId = ufBa.Id,
                Ativo = true
            }
        );

        modelBuilder.Entity<TipoTransporte>().HasData(
            new TipoTransporte { Id = 1, Descricao = "Ônibus", Ativo = true },
            new TipoTransporte { Id = 2, Descricao = "Van", Ativo = true }
        );

        modelBuilder.Entity<CorPredominante>().HasData(
            new CorPredominante { Id = 1, Descricao = "Azul", Ativo = true },
            new CorPredominante { Id = 2, Descricao = "Branco", Ativo = true },
            new CorPredominante { Id = 3, Descricao = "Verde", Ativo = true },
            new CorPredominante { Id = 4, Descricao = "Vermelho", Ativo = true }
        );
    }
}




