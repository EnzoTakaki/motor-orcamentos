using Microsoft.AspNetCore.Mvc;
using MotorOrcamento.Api.Dtos;
using MotorOrcamento.Api.Models;
using MotorOrcamento.Api.Services;

namespace MotorOrcamento.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class OrcamentosController(IOrcamentoService service) : ControllerBase
{
    /// <summary>Lista os orçamentos (mais recentes primeiro), com filtros opcionais.</summary>
    [HttpGet]
    public async Task<ActionResult<List<OrcamentoResponse>>> Listar(
        [FromQuery] int? clienteId, [FromQuery] DateTime? de, [FromQuery] DateTime? ate, [FromQuery] Porte? porte, CancellationToken ct) =>
        Ok(await service.ListarAsync(new OrcamentoFiltro(clienteId, de, ate, porte), ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrcamentoResponse>> Obter(int id, CancellationToken ct) =>
        Ok(await service.ObterAsync(id, ct));

    /// <summary>Calcula e salva o orçamento. Cria o cliente pelo nome se ele ainda não existir.</summary>
    [HttpPost]
    public async Task<ActionResult<OrcamentoResponse>> Criar(OrcamentoRequest request, CancellationToken ct)
    {
        var criado = await service.CriarAsync(request, ct);
        return CreatedAtAction(nameof(Obter), new { id = criado.Id }, criado);
    }

    /// <summary>Calcula o orçamento sem salvar.</summary>
    [HttpPost("simular")]
    public ActionResult<OrcamentoResponse> Simular(OrcamentoRequest request) => Ok(service.Simular(request));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Remover(int id, CancellationToken ct)
    {
        await service.RemoverAsync(id, ct);
        return NoContent();
    }
}
