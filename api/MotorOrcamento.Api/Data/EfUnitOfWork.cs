using MotorOrcamento.Api.Repositories;

namespace MotorOrcamento.Api.Data;

public class EfUnitOfWork(AppDbContext context) : IUnitOfWork
{
    // SaveChangesAsync envia todas as alterações marcadas numa única transação
    public Task SalvarAsync(CancellationToken ct = default) => context.SaveChangesAsync(ct);
}
