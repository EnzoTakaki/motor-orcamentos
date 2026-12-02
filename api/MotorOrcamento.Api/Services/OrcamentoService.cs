using MotorOrcamento.Api.Dtos;
using MotorOrcamento.Api.Models;
using MotorOrcamento.Api.Repositories;

namespace MotorOrcamento.Api.Services;

public interface IOrcamentoService
{
    Task<List<OrcamentoResponse>> ListarAsync(OrcamentoFiltro filtro, CancellationToken ct);
    Task<OrcamentoResponse> ObterAsync(int id, CancellationToken ct);
    Task<OrcamentoResponse> CriarAsync(OrcamentoRequest request, CancellationToken ct);
    OrcamentoResponse Simular(OrcamentoRequest request);
    Task RemoverAsync(int id, CancellationToken ct);
}

public class OrcamentoService(
    IOrcamentoRepository orcamentos,
    IClienteRepository clientes,
    IUnitOfWork unitOfWork,
    ICalculadoraOrcamento calculadora) : IOrcamentoService
{
    public async Task<List<OrcamentoResponse>> ListarAsync(OrcamentoFiltro filtro, CancellationToken ct) =>
        (await orcamentos.ListarAsync(filtro, ct)).Select(o => o.ParaResponse()).ToList();

    public async Task<OrcamentoResponse> ObterAsync(int id, CancellationToken ct) =>
        (await orcamentos.ObterPorIdAsync(id, ct) ?? throw new NaoEncontradoException("Orçamento não encontrado.")).ParaResponse();

    public async Task<OrcamentoResponse> CriarAsync(OrcamentoRequest request, CancellationToken ct)
    {
        var orcamento = MontarECalcular(request);
        orcamento.Cliente = await ResolverClienteAsync(request, ct);
        orcamentos.Adicionar(orcamento);

        // Cliente novo (se houver) + orçamento + módulos: uma única transação
        await unitOfWork.SalvarAsync(ct);
        return orcamento.ParaResponse();
    }

    // Calcula sem gravar (útil para pré-visualizar o preço pela API)
    public OrcamentoResponse Simular(OrcamentoRequest request)
    {
        var orcamento = MontarECalcular(request);
        orcamento.Cliente = new Cliente { Nome = request.ClienteNome?.Trim() ?? string.Empty };
        return orcamento.ParaResponse();
    }

    public async Task RemoverAsync(int id, CancellationToken ct)
    {
        var orcamento = await orcamentos.ObterPorIdAsync(id, ct) ?? throw new NaoEncontradoException("Orçamento não encontrado.");
        orcamentos.Remover(orcamento);
        await unitOfWork.SalvarAsync(ct);
    }

    private Orcamento MontarECalcular(OrcamentoRequest r)
    {
        Validar(r);
        var orcamento = new Orcamento
        {
            Projeto = r.Projeto.Trim(), Porte = r.Porte, Moeda = r.Moeda, Nivel = r.Nivel,
            ValorHora = r.ValorHora, FatorIA = r.FatorIA, ComplexidadeFront = r.ComplexidadeFront,
            ComplexidadeBack = r.ComplexidadeBack, MargemLucro = r.MargemLucro, Aliquota = r.Aliquota,
            Criticidade = r.Criticidade, HorasSLA = r.HorasSLA, CloudBase = r.CloudBase,
        };
        calculadora.Calcular(orcamento, r.Modulos);
        return orcamento;
    }

    // Cliente existente pelo Id, ou busca pelo nome e cadastra se ainda não existir
    private async Task<Cliente> ResolverClienteAsync(OrcamentoRequest r, CancellationToken ct)
    {
        if (r.ClienteId is int id)
            return await clientes.ObterPorIdAsync(id, false, ct) ?? throw new RegraDeNegocioException("Cliente informado não existe.");

        var nome = r.ClienteNome?.Trim();
        if (string.IsNullOrEmpty(nome)) throw new RegraDeNegocioException("Informe o cliente do orçamento.");

        var existente = await clientes.ObterPorNomeAsync(nome, ct);
        if (existente is not null) return existente;

        var novo = new Cliente { Nome = nome, Porte = r.Porte };
        clientes.Adicionar(novo);
        return novo;
    }

    private static void Validar(OrcamentoRequest r)
    {
        if (string.IsNullOrWhiteSpace(r.Projeto)) throw new RegraDeNegocioException("O nome do projeto é obrigatório.");
        var desconhecidos = r.Modulos.Except(Catalogo.Modulos.Select(m => m.Codigo)).ToList();
        if (desconhecidos.Count > 0) throw new RegraDeNegocioException($"Módulo(s) desconhecido(s): {string.Join(", ", desconhecidos)}.");
        if (r.Modulos.Count == 0) throw new RegraDeNegocioException("Selecione pelo menos 1 módulo.");
        if (!Catalogo.FatoresIA.Contains(r.FatorIA)) throw new RegraDeNegocioException("Fator de IA inválido (use 0.1, 0.3 ou 0.5).");
        if (!Catalogo.ComplexidadesFront.Contains(r.ComplexidadeFront)) throw new RegraDeNegocioException("Complexidade de frontend inválida.");
        if (!Catalogo.ComplexidadesBack.Contains(r.ComplexidadeBack)) throw new RegraDeNegocioException("Complexidade de backend inválida.");
        if (!Catalogo.Aliquotas.Contains(r.Aliquota)) throw new RegraDeNegocioException("Alíquota de imposto inválida.");
    }
}
