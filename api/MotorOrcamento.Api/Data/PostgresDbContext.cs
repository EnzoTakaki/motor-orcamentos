using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MotorOrcamento.Api.Data;

// Contexto do PostgreSQL (produção). Mesmo mapeamento do AppDbContext, mas com as
// migrations próprias em Migrations/Postgres, porque o SQL gerado é diferente do SQLite.
public class PostgresDbContext(DbContextOptions<PostgresDbContext> options) : AppDbContext(options);

// Usado só pelo "dotnet ef migrations add ... --context PostgresDbContext".
// Gerar uma migration não conecta no banco; a string abaixo é só para o EF saber o provedor.
public class PostgresDbContextFactory : IDesignTimeDbContextFactory<PostgresDbContext>
{
    public PostgresDbContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<PostgresDbContext>()
            .UseNpgsql("Host=localhost;Database=motor_orcamento;Username=postgres;Password=postgres")
            .Options);
}
