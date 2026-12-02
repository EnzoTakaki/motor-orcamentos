namespace MotorOrcamento.Api.Models;

// Item do orçamento (lado "N" de Orcamento). Copia nome, horas e PF do catálogo
// no momento do orçamento, para o histórico não mudar se o catálogo mudar.
public class OrcamentoModulo
{
    public int Id { get; set; }
    public int OrcamentoId { get; set; }
    public Orcamento? Orcamento { get; set; }

    public string Codigo { get; set; } = string.Empty;   // id do catálogo (ex.: "auth")
    public string Nome { get; set; } = string.Empty;
    public int Horas { get; set; }
    public int PontosFuncao { get; set; }
    public bool UsaIA { get; set; }
}
