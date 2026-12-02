using MotorOrcamento.Api.Models;

namespace MotorOrcamento.Api.Services;

// Tabelas de referência da precificação (as mesmas do site em web/lib/orcamento.ts).
public static class Catalogo
{
    public record ModuloCatalogo(string Codigo, string Nome, string Categoria, int Horas, int PontosFuncao, bool UsaIA = false);
    public record ConfigPorte(string Rotulo, decimal FatorDesconto, decimal TokensMes);

    public static readonly IReadOnlyList<ModuloCatalogo> Modulos =
    [
        new("auth", "Auth OAuth2 / JWT", "seguranca", 20, 15),
        new("2fa", "Autenticação 2FA & Biometria", "seguranca", 30, 25),
        new("rbac", "Gestão de Permissões (RBAC)", "seguranca", 25, 20),
        new("dashboard", "Dashboard Interativo com Gráficos", "frontend", 60, 50),
        new("crud", "CRUD Básico de Entidades", "frontend", 15, 12),
        new("i18n", "Interface Multi-idioma (i18n)", "frontend", 35, 30),
        new("checkout", "Checkout & Gateways de Pagamento", "backend", 50, 45),
        new("agenda", "Motor de Agendamento / Reservas", "backend", 40, 35),
        new("export", "Emissão e Exportação de PDF/Excel", "backend", 45, 40),
        new("chatbot", "Chatbot IA Assistente (LLM)", "ia", 70, 65, true),
        new("rag", "Busca em Documentos (RAG / Embeddings)", "ia", 90, 80, true),
        new("visao", "Classificação / Visão Computacional", "ia", 50, 45, true),
    ];

    public static readonly IReadOnlyDictionary<Porte, ConfigPorte> Portes = new Dictionary<Porte, ConfigPorte>
    {
        [Porte.Pequena] = new("Pequena / Startup", 0.80m, 800m),
        [Porte.Media] = new("Média Empresa", 0.92m, 2500m),
        [Porte.Grande] = new("Grande Corporação", 1.00m, 12000m),
    };

    public static readonly IReadOnlyDictionary<Criticidade, decimal> FatoresSLA = new Dictionary<Criticidade, decimal>
    {
        [Criticidade.Nenhum] = 1.0m, [Criticidade.Baixo] = 1.0m, [Criticidade.Medio] = 1.2m,
        [Criticidade.Alto] = 1.5m, [Criticidade.Urgente] = 2.0m,
    };

    // Valores aceitos (os mesmos das listas do site)
    public static readonly decimal[] FatoresIA = [0.1m, 0.3m, 0.5m];
    public static readonly decimal[] ComplexidadesFront = [1.0m, 1.2m, 1.5m];
    public static readonly decimal[] ComplexidadesBack = [1.0m, 1.3m, 1.7m];
    public static readonly decimal[] Aliquotas = [0.06m, 0.1425m, 0.165m, 0m];
}
