using System.ComponentModel.DataAnnotations;
using MotorOrcamento.Api.Models;

namespace MotorOrcamento.Api.Dtos;

public record ClienteRequest(
    [Required(ErrorMessage = "O nome é obrigatório.")][StringLength(150)] string Nome,
    [StringLength(20)] string? Documento,
    [StringLength(150)] string? Email,
    Porte Porte = Porte.Pequena);

// PATCH: todos os campos opcionais; só o que vier preenchido é alterado.
public record ClienteAtualizacaoRequest(
    [StringLength(150)] string? Nome,
    [StringLength(20)] string? Documento,
    [StringLength(150)] string? Email,
    Porte? Porte);

public record ClienteResponse(
    int Id, string Nome, string? Documento, string? Email, Porte Porte, DateTime DataCadastro,
    int QuantidadeOrcamentos, decimal ValorTotalOrcado, DateTime? UltimoOrcamento);

public record ClienteDetalheResponse(
    int Id, string Nome, string? Documento, string? Email, Porte Porte, DateTime DataCadastro,
    IReadOnlyList<OrcamentoResponse> Orcamentos);
