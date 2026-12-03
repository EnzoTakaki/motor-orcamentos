using Microsoft.EntityFrameworkCore;
using MotorOrcamento.Api.Models;

namespace MotorOrcamento.Api.Data;

// Contexto do SQLite (desenvolvimento local). O PostgresDbContext herda deste e reaproveita todo o mapeamento.
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Usado pelas classes filhas (ex.: PostgresDbContext), que têm o próprio conjunto de migrations
    protected AppDbContext(DbContextOptions options) : base(options) { }

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Orcamento> Orcamentos => Set<Orcamento>();
    public DbSet<OrcamentoModulo> OrcamentoModulos => Set<OrcamentoModulo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ---------- Cliente ----------
        modelBuilder.Entity<Cliente>(e =>
        {
            e.HasKey(c => c.Id);
            e.Property(c => c.Nome).HasMaxLength(150).IsRequired();
            e.Property(c => c.Documento).HasMaxLength(20);
            e.Property(c => c.Email).HasMaxLength(150);
            e.Property(c => c.Porte).HasConversion<string>().HasMaxLength(10);
            e.HasIndex(c => c.Nome);
            e.HasIndex(c => c.Documento).IsUnique();   // CPF/CNPJ não se repete (nulos são permitidos)
        });

        // ---------- Orcamento ----------
        modelBuilder.Entity<Orcamento>(e =>
        {
            e.HasKey(o => o.Id);
            e.Property(o => o.Projeto).HasMaxLength(150).IsRequired();
            e.Property(o => o.Porte).HasConversion<string>().HasMaxLength(10);
            e.Property(o => o.Moeda).HasConversion<string>().HasMaxLength(3);
            e.Property(o => o.Nivel).HasConversion<string>().HasMaxLength(10);
            e.Property(o => o.Criticidade).HasConversion<string>().HasMaxLength(10);
            e.HasIndex(o => o.DataCriacao);

            // Relacionamento 1:N — um Cliente possui muitos Orçamentos.
            // Excluir o cliente exclui os orçamentos dele (cascade).
            e.HasOne(o => o.Cliente)
             .WithMany(c => c.Orcamentos)
             .HasForeignKey(o => o.ClienteId)
             .IsRequired()
             .OnDelete(DeleteBehavior.Cascade);
        });

        // ---------- OrcamentoModulo ----------
        modelBuilder.Entity<OrcamentoModulo>(e =>
        {
            e.HasKey(m => m.Id);
            e.Property(m => m.Codigo).HasMaxLength(30).IsRequired();
            e.Property(m => m.Nome).HasMaxLength(100).IsRequired();

            // Relacionamento 1:N — um Orçamento possui muitos Módulos.
            e.HasOne(m => m.Orcamento)
             .WithMany(o => o.Modulos)
             .HasForeignKey(m => m.OrcamentoId)
             .IsRequired()
             .OnDelete(DeleteBehavior.Cascade);
        });

        // O SQLite não guarda o fuso das datas: tudo é gravado em UTC e lido de volta como UTC
        var utc = new Microsoft.EntityFrameworkCore.Storage.ValueConversion.ValueConverter<DateTime, DateTime>(
            v => v.Kind == DateTimeKind.Utc ? v : v.ToUniversalTime(),
            v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
        foreach (var propriedade in modelBuilder.Model.GetEntityTypes()
                     .SelectMany(t => t.GetProperties())
                     .Where(p => p.ClrType == typeof(DateTime)))
        {
            propriedade.SetValueConverter(utc);
        }

        // O SQLite não tem tipo decimal nativo: o EF gravaria como TEXT, e aí SUM/ORDER BY
        // não funcionam no banco. Convertendo para REAL (double), as somas por cliente
        // passam a ser feitas pelo próprio SQLite. Em SQL Server/PostgreSQL isso não seria necessário.
        if (Database.IsSqlite())
        {
            foreach (var propriedade in modelBuilder.Model.GetEntityTypes()
                         .SelectMany(t => t.GetProperties())
                         .Where(p => p.ClrType == typeof(decimal)))
            {
                propriedade.SetValueConverter(new Microsoft.EntityFrameworkCore.Storage.ValueConversion.CastingConverter<decimal, double>());
            }
        }
    }
}
