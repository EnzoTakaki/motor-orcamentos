namespace MotorOrcamento.Api.Models;

// Entidade principal (lado "1"): um cliente possui vários orçamentos.
public class Cliente
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Documento { get; set; }   // CPF ou CNPJ (opcional)
    public string? Email { get; set; }
    public Porte Porte { get; set; } = Porte.Pequena;
    public DateTime DataCadastro { get; set; } = DateTime.UtcNow;

    // Navegação de coleção (1:N)
    public ICollection<Orcamento> Orcamentos { get; set; } = new List<Orcamento>();
}
