using Microsoft.EntityFrameworkCore;
using MotorOrcamento.Api.Dtos;
using MotorOrcamento.Api.Models;
using MotorOrcamento.Api.Repositories;

namespace MotorOrcamento.Api.Data;

public class OrcamentoRepositoryEf(AppDbContext context) : IOrcamentoRepository
{
    public Task<List<Orcamento>> ListarAsync(OrcamentoFiltro filtro, CancellationToken ct = default)
    {
        var consulta = context.Orcamentos
            .AsNoTracking()
            .Include(o => o.Cliente)
            .Include(o => o.Modulos)
            .AsSplitQuery()   // 1 SELECT para orçamentos + 1 para módulos (evita multiplicar linhas no JOIN)
            .AsQueryable();

        if (filtro.ClienteId is int clienteId) consulta = consulta.Where(o => o.ClienteId == clienteId);
        if (filtro.Porte is Porte porte) consulta = consulta.Where(o => o.Porte == porte);
        if (filtro.De is DateTime de) consulta = consulta.Where(o => o.DataCriacao >= de);
        if (filtro.Ate is DateTime ate) consulta = consulta.Where(o => o.DataCriacao <= ate);

        return consulta.OrderByDescending(o => o.DataCriacao).ToListAsync(ct);
    }

    public Task<Orcamento?> ObterPorIdAsync(int id, CancellationToken ct = default) =>
        context.Orcamentos
            .Include(o => o.Cliente)
            .Include(o => o.Modulos)
            .FirstOrDefaultAsync(o => o.Id == id, ct);

    public void Adicionar(Orcamento orcamento) => context.Orcamentos.Add(orcamento);
    public void Remover(Orcamento orcamento) => context.Orcamentos.Remove(orcamento);
}
