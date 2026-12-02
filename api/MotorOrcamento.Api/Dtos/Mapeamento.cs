using MotorOrcamento.Api.Models;

namespace MotorOrcamento.Api.Dtos;

// Conversões entidade -> DTO (mapeamento manual: simples e sem dependências extras)
public static class Mapeamento
{
    public static OrcamentoResponse ParaResponse(this Orcamento o) => new(
        o.Id, DateTime.SpecifyKind(o.DataCriacao, DateTimeKind.Utc), o.ClienteId, o.Cliente?.Nome ?? string.Empty,
        o.Projeto, o.Porte, o.Moeda, o.Nivel, o.ValorHora, o.FatorIA,
        o.ComplexidadeFront, o.ComplexidadeBack, o.MargemLucro, o.Aliquota,
        o.Criticidade, o.HorasSLA, o.CloudBase,
        o.Modulos.Select(m => new ModuloResponse(m.Codigo, m.Nome, m.Horas, m.PontosFuncao, m.UsaIA)).ToList(),
        o.TotalPF, o.PfHumano, o.PfIA, o.HorasBrutas, o.HorasPoupadasIA, o.HorasFinais,
        o.CustoTecnico, o.CustoComplexidade, o.CustoAjustadoPorte, o.ValorLucro,
        o.ValorImposto, o.PrecoFinal, o.PrazoSemanas, o.ValorSLA, o.TokensMes, o.RecorrenteCloud);

    public static ClienteDetalheResponse ParaDetalhe(this Cliente c) => new(
        c.Id, c.Nome, c.Documento, c.Email, c.Porte, DateTime.SpecifyKind(c.DataCadastro, DateTimeKind.Utc),
        c.Orcamentos.OrderByDescending(o => o.DataCriacao).Select(o => { o.Cliente = c; return o.ParaResponse(); }).ToList());
}
