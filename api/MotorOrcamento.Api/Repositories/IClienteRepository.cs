using MotorOrcamento.Api.Dtos;
using MotorOrcamento.Api.Models;

namespace MotorOrcamento.Api.Repositories;

public interface IClienteRepository
{
    Task<List<ClienteResponse>> ListarComTotaisAsync(string? busca, CancellationToken ct = default);
    Task<Cliente?> ObterPorIdAsync(int id, bool incluirOrcamentos = false, CancellationToken ct = default);
    Task<Cliente?> ObterPorNomeAsync(string nome, CancellationToken ct = default);
    Task<bool> DocumentoEmUsoAsync(string documento, int? ignorarId = null, CancellationToken ct = default);
    void Adicionar(Cliente cliente);
    void Remover(Cliente cliente);
}
