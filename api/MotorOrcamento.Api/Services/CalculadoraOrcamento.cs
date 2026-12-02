using MotorOrcamento.Api.Models;

namespace MotorOrcamento.Api.Services;

public interface ICalculadoraOrcamento
{
    /// <summary>Preenche módulos e valores calculados do orçamento a partir dos parâmetros informados.</summary>
    void Calcular(Orcamento orcamento, IEnumerable<string> codigosModulos);
}

// Motor de cálculo: mesma fórmula da calculadora do site (computarOrcamento em web/lib/orcamento.ts).
// Fica no servidor para que o preço gravado não dependa do que o navegador enviar.
public class CalculadoraOrcamento : ICalculadoraOrcamento
{
    public void Calcular(Orcamento o, IEnumerable<string> codigosModulos)
    {
        var codigos = codigosModulos.Distinct().ToHashSet();
        var modulos = Catalogo.Modulos.Where(m => codigos.Contains(m.Codigo)).ToList();
        var porte = Catalogo.Portes[o.Porte];

        o.Modulos = modulos.Select(m => new OrcamentoModulo
        {
            Codigo = m.Codigo, Nome = m.Nome, Horas = m.Horas, PontosFuncao = m.PontosFuncao, UsaIA = m.UsaIA,
        }).ToList();

        o.HorasBrutas = modulos.Sum(m => m.Horas);
        o.TotalPF = modulos.Sum(m => m.PontosFuncao);
        var temIA = modulos.Any(m => m.UsaIA);

        o.PfIA = o.TotalPF * o.FatorIA;
        o.PfHumano = o.TotalPF - o.PfIA;
        o.HorasPoupadasIA = o.HorasBrutas * o.FatorIA;
        o.HorasFinais = o.HorasBrutas == 0 ? 0 : Math.Max(1, o.HorasBrutas - o.HorasPoupadasIA);

        o.CustoTecnico = o.HorasFinais * o.ValorHora;
        var fatorComplexidade = (o.ComplexidadeFront + o.ComplexidadeBack) / 2;
        o.CustoComplexidade = o.CustoTecnico * fatorComplexidade;
        o.CustoAjustadoPorte = o.CustoComplexidade * porte.FatorDesconto;

        o.ValorLucro = o.CustoAjustadoPorte * (o.MargemLucro / 100);
        var subtotal = o.CustoAjustadoPorte + o.ValorLucro;
        o.ValorImposto = subtotal * o.Aliquota;
        o.PrecoFinal = Math.Round(subtotal + o.ValorImposto, 2);

        o.PrazoSemanas = o.HorasFinais == 0 ? 0 : (int)Math.Ceiling(o.HorasFinais / 40);
        o.ValorSLA = o.Criticidade == Criticidade.Nenhum ? 0 : o.HorasSLA * o.ValorHora * Catalogo.FatoresSLA[o.Criticidade];
        o.TokensMes = temIA ? porte.TokensMes : 0;
        o.RecorrenteCloud = o.CloudBase + o.TokensMes;
    }
}
