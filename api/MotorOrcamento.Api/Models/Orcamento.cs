namespace MotorOrcamento.Api.Models;

// Entidade dependente (lado "N" de Cliente) e principal (lado "1" de OrcamentoModulo).
// Guarda os parâmetros informados E os valores calculados no momento em que foi salvo,
// para que a proposta não mude se as regras de preço mudarem depois.
public class Orcamento
{
    public int Id { get; set; }
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    // Chave estrangeira + navegação de referência para o Cliente
    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }

    // ---- Parâmetros informados na calculadora ----
    public string Projeto { get; set; } = string.Empty;
    public Porte Porte { get; set; }
    public Moeda Moeda { get; set; }
    public NivelEquipe Nivel { get; set; }
    public decimal ValorHora { get; set; }
    public decimal FatorIA { get; set; }
    public decimal ComplexidadeFront { get; set; }
    public decimal ComplexidadeBack { get; set; }
    public decimal MargemLucro { get; set; }      // em %
    public decimal Aliquota { get; set; }         // fração (0.06 = 6%)
    public Criticidade Criticidade { get; set; }
    public decimal HorasSLA { get; set; }
    public decimal CloudBase { get; set; }

    // ---- Resultado calculado pelo servidor ----
    public int TotalPF { get; set; }
    public decimal PfHumano { get; set; }
    public decimal PfIA { get; set; }
    public int HorasBrutas { get; set; }
    public decimal HorasPoupadasIA { get; set; }
    public decimal HorasFinais { get; set; }
    public decimal CustoTecnico { get; set; }
    public decimal CustoComplexidade { get; set; }
    public decimal CustoAjustadoPorte { get; set; }
    public decimal ValorLucro { get; set; }
    public decimal ValorImposto { get; set; }
    public decimal PrecoFinal { get; set; }
    public int PrazoSemanas { get; set; }
    public decimal ValorSLA { get; set; }
    public decimal TokensMes { get; set; }
    public decimal RecorrenteCloud { get; set; }

    // Navegação de coleção (1:N) para os módulos escolhidos
    public ICollection<OrcamentoModulo> Modulos { get; set; } = new List<OrcamentoModulo>();
}
