using System.ComponentModel.DataAnnotations;
using MotorOrcamento.Api.Models;

namespace MotorOrcamento.Api.Dtos;

// Entrada do orçamento: só os parâmetros. Os valores são calculados pela API.
// Informe ClienteId (cliente existente) OU ClienteNome (busca pelo nome e cria se não existir).
public record OrcamentoRequest(
    int? ClienteId,
    [StringLength(150)] string? ClienteNome,
    [Required(ErrorMessage = "O nome do projeto é obrigatório.")][StringLength(150)] string Projeto,
    Porte Porte,
    Moeda Moeda,
    NivelEquipe Nivel,
    [Range(1, 10000, ErrorMessage = "O valor hora deve ser maior que zero.")] decimal ValorHora,
    decimal FatorIA,
    decimal ComplexidadeFront,
    decimal ComplexidadeBack,
    [Range(0, 500)] decimal MargemLucro,
    decimal Aliquota,
    Criticidade Criticidade,
    [Range(0, 10000)] decimal HorasSLA,
    [Range(0, 10000000)] decimal CloudBase,
    [Required][MinLength(1, ErrorMessage = "Selecione pelo menos 1 módulo.")] List<string> Modulos);

public record OrcamentoFiltro(int? ClienteId, DateTime? De, DateTime? Ate, Porte? Porte);

public record ModuloResponse(string Codigo, string Nome, int Horas, int PontosFuncao, bool UsaIA);

public record OrcamentoResponse(
    int Id, DateTime DataCriacao, int ClienteId, string ClienteNome,
    string Projeto, Porte Porte, Moeda Moeda, NivelEquipe Nivel, decimal ValorHora, decimal FatorIA,
    decimal ComplexidadeFront, decimal ComplexidadeBack, decimal MargemLucro, decimal Aliquota,
    Criticidade Criticidade, decimal HorasSLA, decimal CloudBase,
    IReadOnlyList<ModuloResponse> Modulos,
    int TotalPF, decimal PfHumano, decimal PfIA, int HorasBrutas, decimal HorasPoupadasIA, decimal HorasFinais,
    decimal CustoTecnico, decimal CustoComplexidade, decimal CustoAjustadoPorte, decimal ValorLucro,
    decimal ValorImposto, decimal PrecoFinal, int PrazoSemanas, decimal ValorSLA, decimal TokensMes, decimal RecorrenteCloud);
