using MotorOrcamento.Api.Dtos;
using MotorOrcamento.Api.Models;

namespace MotorOrcamento.Api.Repositories;

public interface IOrcamentoRepository
{
    Task<List<Orcamento>> ListarAsync(OrcamentoFiltro filtro, CancellationToken ct = default);
    Task<Orcamento?> ObterPorIdAsync(int id, CancellationToken ct = default);
    void Adicionar(Orcamento orcamento);
    void Remover(Orcamento orcamento);
}
