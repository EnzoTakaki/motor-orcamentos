using Microsoft.EntityFrameworkCore;
using MotorOrcamento.Api.Data;
using Npgsql;

namespace MotorOrcamento.Api.Infra;

public static class BancoDeDados
{
    /// <summary>
    /// Registra o banco de dados:
    /// - Se existir a variável DATABASE_URL (ou ConnectionStrings:Postgres): PostgreSQL (produção, ex.: Neon).
    /// - Senão: SQLite em arquivo (desenvolvimento local, sem instalar nada).
    /// Os repositórios pedem sempre AppDbContext; a injeção de dependência entrega o contexto certo.
    /// </summary>
    public static IServiceCollection AddBancoDeDados(this IServiceCollection services, IConfiguration config, out string provedor)
    {
        var postgres = config["DATABASE_URL"] ?? config.GetConnectionString("Postgres");

        if (!string.IsNullOrWhiteSpace(postgres))
        {
            provedor = "PostgreSQL";
            services.AddDbContext<PostgresDbContext>(o => o.UseNpgsql(ConverterUrl(postgres)));
            services.AddScoped<AppDbContext>(sp => sp.GetRequiredService<PostgresDbContext>());
        }
        else
        {
            provedor = "SQLite";
            services.AddDbContext<AppDbContext>(o => o.UseSqlite(config.GetConnectionString("DefaultConnection")));
        }
        return services;
    }

    // Neon/Render entregam a conexão no formato URL: postgresql://usuario:senha@host/banco?sslmode=require
    // O Npgsql espera "Host=...;Username=...". Aceitamos os dois formatos.
    private static string ConverterUrl(string valor)
    {
        if (!valor.StartsWith("postgres://") && !valor.StartsWith("postgresql://")) return valor;

        var uri = new Uri(valor);
        var credenciais = uri.UserInfo.Split(':', 2);
        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.IsDefaultPort || uri.Port <= 0 ? 5432 : uri.Port,
            Database = uri.AbsolutePath.TrimStart('/'),
            Username = Uri.UnescapeDataString(credenciais[0]),
            Password = credenciais.Length > 1 ? Uri.UnescapeDataString(credenciais[1]) : null,
            SslMode = SslMode.Require,
        };
        // Repassa parâmetros simples da URL (ex.: sslmode=verify-full). "channel_binding" é ignorado.
        foreach (var par in uri.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var partes = par.Split('=', 2);
            if (partes.Length == 2 && partes[0].Equals("sslmode", StringComparison.OrdinalIgnoreCase)
                && Enum.TryParse<SslMode>(partes[1].Replace("-", ""), true, out var modo))
                builder.SslMode = modo;
        }
        return builder.ConnectionString;
    }
}
