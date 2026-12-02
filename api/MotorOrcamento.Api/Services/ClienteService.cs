using MotorOrcamento.Api.Dtos;
using MotorOrcamento.Api.Models;
using MotorOrcamento.Api.Repositories;

namespace MotorOrcamento.Api.Services;

public interface IClienteService
{
    Task<List<ClienteResponse>> ListarAsync(string? busca, CancellationToken ct);
    Task<ClienteDetalheResponse> ObterAsync(int id, CancellationToken ct);
    Task<ClienteDetalheResponse> CriarAsync(ClienteRequest request, CancellationToken ct);
    Task<ClienteDetalheResponse> AtualizarAsync(int id, ClienteAtualizacaoRequest request, CancellationToken ct);
    Task RemoverAsync(int id, CancellationToken ct);
}

public class ClienteService(IClienteRepository clientes, IUnitOfWork unitOfWork) : IClienteService
{
    public Task<List<ClienteResponse>> ListarAsync(string? busca, CancellationToken ct) => clientes.ListarComTotaisAsync(busca, ct);

    public async Task<ClienteDetalheResponse> ObterAsync(int id, CancellationToken ct) =>
        (await ObterOuFalharAsync(id, incluirOrcamentos: true, ct)).ParaDetalhe();

    public async Task<ClienteDetalheResponse> CriarAsync(ClienteRequest request, CancellationToken ct)
    {
        var nome = Normalizar(request.Nome) ?? throw new RegraDeNegocioException("O nome do cliente é obrigatório.");
        if (await clientes.ObterPorNomeAsync(nome, ct) is not null)
            throw new RegraDeNegocioException($"Já existe um cliente chamado \"{nome}\".");

        var documento = NormalizarDocumento(request.Documento);
        if (documento is not null && await clientes.DocumentoEmUsoAsync(documento, null, ct))
            throw new RegraDeNegocioException("Já existe um cliente com este CPF/CNPJ.");

        var cliente = new Cliente { Nome = nome, Documento = documento, Email = NormalizarEmail(request.Email), Porte = request.Porte };
        clientes.Adicionar(cliente);
        await unitOfWork.SalvarAsync(ct);
        return cliente.ParaDetalhe();
    }

    public async Task<ClienteDetalheResponse> AtualizarAsync(int id, ClienteAtualizacaoRequest request, CancellationToken ct)
    {
        var cliente = await ObterOuFalharAsync(id, incluirOrcamentos: true, ct);

        if (Normalizar(request.Nome) is string nome && !nome.Equals(cliente.Nome, StringComparison.OrdinalIgnoreCase))
        {
            var mesmoNome = await clientes.ObterPorNomeAsync(nome, ct);
            if (mesmoNome is not null && mesmoNome.Id != id)
                throw new RegraDeNegocioException($"Já existe um cliente chamado \"{nome}\".");
            cliente.Nome = nome;
        }
        else if (request.Nome is not null && Normalizar(request.Nome) is null)
        {
            throw new RegraDeNegocioException("O nome do cliente não pode ficar vazio.");
        }

        if (request.Documento is not null)
        {
            var documento = NormalizarDocumento(request.Documento);
            if (documento is not null && await clientes.DocumentoEmUsoAsync(documento, id, ct))
                throw new RegraDeNegocioException("Já existe outro cliente com este CPF/CNPJ.");
            cliente.Documento = documento;
        }

        if (request.Email is not null) cliente.Email = NormalizarEmail(request.Email);   // "" apaga o e-mail
        if (request.Porte is Porte porte) cliente.Porte = porte;

        // O cliente veio rastreado pelo EF: o ChangeTracker detecta só as colunas alteradas
        await unitOfWork.SalvarAsync(ct);
        return cliente.ParaDetalhe();
    }

    public async Task RemoverAsync(int id, CancellationToken ct)
    {
        var cliente = await ObterOuFalharAsync(id, incluirOrcamentos: false, ct);
        clientes.Remover(cliente);         // os orçamentos do cliente são removidos em cascata
        await unitOfWork.SalvarAsync(ct);
    }

    private async Task<Cliente> ObterOuFalharAsync(int id, bool incluirOrcamentos, CancellationToken ct) =>
        await clientes.ObterPorIdAsync(id, incluirOrcamentos, ct) ?? throw new NaoEncontradoException("Cliente não encontrado.");

    private static string? Normalizar(string? texto) => string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();

    // E-mail é opcional: vazio vira null; preenchido precisa ter formato válido
    private static string? NormalizarEmail(string? email)
    {
        var valor = Normalizar(email);
        if (valor is not null && !System.Net.Mail.MailAddress.TryCreate(valor, out _))
            throw new RegraDeNegocioException("E-mail inválido.");
        return valor;
    }

    // Guarda só os dígitos do CPF/CNPJ, para "123.456.789-00" e "12345678900" serem iguais
    private static string? NormalizarDocumento(string? documento)
    {
        var digitos = new string((documento ?? string.Empty).Where(char.IsDigit).ToArray());
        if (digitos.Length == 0) return null;
        if (digitos.Length is not (11 or 14)) throw new RegraDeNegocioException("O CPF deve ter 11 dígitos e o CNPJ, 14.");
        return digitos;
    }
}
