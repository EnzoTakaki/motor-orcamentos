namespace MotorOrcamento.Api.Repositories;

// Unit of Work: os repositórios só marcam as alterações; o Service decide quando gravar.
// Assim, criar um cliente novo + o orçamento dele acontece numa única transação.
public interface IUnitOfWork
{
    Task SalvarAsync(CancellationToken ct = default);
}
