using Microsoft.EntityFrameworkCore;
using MotorOrcamento.Api.Dtos;
using MotorOrcamento.Api.Models;
using MotorOrcamento.Api.Repositories;

namespace MotorOrcamento.Api.Data;

public class ClienteRepositoryEf(AppDbContext context) : IClienteRepository
{
    // Projeção direto no SQL: COUNT e SUM dos orçamentos de cada cliente, sem carregar os orçamentos.
    // AsNoTracking: leitura pura, o EF não precisa rastrear mudanças.
    public Task<List<ClienteResponse>> ListarComTotaisAsync(string? busca, CancellationToken ct = default)
    {
        var consulta = context.Clientes.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(busca))
        {
            // lower() + contains: busca sem diferenciar maiúsculas, igual no SQLite e no PostgreSQL
            var termo = busca.Trim().ToLower();
            consulta = consulta.Where(c => c.Nome.ToLower().Contains(termo) || (c.Documento != null && c.Documento.Contains(termo)));
        }

        return consulta
            .OrderBy(c => c.Nome)
            .Select(c => new ClienteResponse(
                c.Id, c.Nome, c.Documento, c.Email, c.Porte, c.DataCadastro,
                c.Orcamentos.Count(),
                c.Orcamentos.Sum(o => (decimal?)o.PrecoFinal) ?? 0,
                c.Orcamentos.Max(o => (DateTime?)o.DataCriacao)))
            .ToListAsync(ct);
    }

    public Task<Cliente?> ObterPorIdAsync(int id, bool incluirOrcamentos = false, CancellationToken ct = default)
    {
        IQueryable<Cliente> consulta = context.Clientes;
        if (incluirOrcamentos)
            consulta = consulta.Include(c => c.Orcamentos).ThenInclude(o => o.Modulos).AsSplitQuery();
        return consulta.FirstOrDefaultAsync(c => c.Id == id, ct);
    }

    // Comparação sem diferenciar maiúsculas/minúsculas (lower() no SQLite)
    public Task<Cliente?> ObterPorNomeAsync(string nome, CancellationToken ct = default)
    {
        var alvo = nome.Trim().ToLower();
        return context.Clientes.FirstOrDefaultAsync(c => c.Nome.ToLower() == alvo, ct);
    }

    public Task<bool> DocumentoEmUsoAsync(string documento, int? ignorarId = null, CancellationToken ct = default) =>
        context.Clientes.AnyAsync(c => c.Documento == documento && (ignorarId == null || c.Id != ignorarId), ct);

    public void Adicionar(Cliente cliente) => context.Clientes.Add(cliente);
    public void Remover(Cliente cliente) => context.Clientes.Remove(cliente);
}
