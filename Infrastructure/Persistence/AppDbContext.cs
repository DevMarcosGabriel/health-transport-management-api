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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureTransporte(modelBuilder);
        ConfigureLinha(modelBuilder);
        ConfigureEscala(modelBuilder);
        ConfigureMunicipio(modelBuilder);

        SeedData(modelBuilder);
    }

    private static void ConfigureTransporte(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Transporte>(entity =>
        {
            entity.Property(e => e.Id)
                  .ValueGeneratedOnAdd();

            entity.HasIndex(e => e.Placa)
                  .IsUnique();

            entity.Property(e => e.Placa)
                  .IsRequired()
                  .HasMaxLength(10);

            entity.Property(e => e.MarcaModelo)
                  .IsRequired()
                  .HasMaxLength(100);

            entity.Property(e => e.Identificacao)
                  .IsRequired()
                  .HasMaxLength(100);

            entity.HasOne(e => e.TipoTransporte)
                  .WithMany(t => t.Transportes)
                  .HasForeignKey(e => e.TipoTransporteId);

            entity.HasOne(e => e.CorPredominante)
                  .WithMany(c => c.Transportes)
                  .HasForeignKey(e => e.CorPredominanteId);
        });
    }

    private static void ConfigureMunicipio(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Uf>(entity =>
        {
            entity.Property(e => e.Id)
                  .ValueGeneratedOnAdd();

            entity.HasIndex(e => e.Sigla)
                  .IsUnique();

            entity.Property(e => e.Nome)
                  .IsRequired()
                  .HasMaxLength(50);

            entity.Property(e => e.Sigla)
                  .IsRequired()
                  .HasMaxLength(2);
        });

        modelBuilder.Entity<Municipio>(entity =>
        {
            entity.Property(e => e.Id)
                  .ValueGeneratedOnAdd();

            entity.HasIndex(e => new { e.Nome, e.UfId })
                  .IsUnique();

            entity.Property(e => e.Nome)
                  .IsRequired()
                  .HasMaxLength(100);

            entity.HasOne(e => e.Uf)
                  .WithMany(u => u.Municipios)
                  .HasForeignKey(e => e.UfId);
        });
    }

    private static void ConfigureLinha(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Linha>(entity =>
        {
            entity.Property(e => e.Id)
                  .ValueGeneratedOnAdd();

            entity.Property(e => e.Nome)
                  .IsRequired()
                  .HasMaxLength(150);

            entity.HasOne(e => e.MunicipioOrigem)
                  .WithMany()
                  .HasForeignKey(e => e.MunicipioOrigemId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.MunicipioDestino)
                  .WithMany()
                  .HasForeignKey(e => e.MunicipioDestinoId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => new { e.MunicipioOrigemId, e.MunicipioDestinoId });
        });
    }

    private static void ConfigureEscala(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Escala>(entity =>
        {
            entity.Property(e => e.Id)
                  .ValueGeneratedOnAdd();

            entity.HasOne(e => e.Linha)
                  .WithMany()
                  .HasForeignKey(e => e.LinhaId);

            entity.HasOne(e => e.Motorista)
                  .WithMany(m => m.Escalas)
                  .HasForeignKey(e => e.MotoristaId);

            entity.HasIndex(e => new { e.LinhaId, e.DataEscala, e.HoraSaida })
                  .IsUnique();
        });
    }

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




