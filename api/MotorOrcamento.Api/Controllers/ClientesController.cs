using Microsoft.AspNetCore.Mvc;
using MotorOrcamento.Api.Dtos;
using MotorOrcamento.Api.Services;

namespace MotorOrcamento.Api.Controllers;

// Controller: só traduz HTTP <-> Service. Erros de regra viram 400/404 no tratador global.
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ClientesController(IClienteService service) : ControllerBase
{
    /// <summary>Lista os clientes com a quantidade e o valor total de orçamentos.</summary>
    [HttpGet]
    public async Task<ActionResult<List<ClienteResponse>>> Listar([FromQuery] string? busca, CancellationToken ct) =>
        Ok(await service.ListarAsync(busca, ct));

    /// <summary>Detalhe do cliente com todos os orçamentos dele.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClienteDetalheResponse>> Obter(int id, CancellationToken ct) =>
        Ok(await service.ObterAsync(id, ct));

    [HttpPost]
    public async Task<ActionResult<ClienteDetalheResponse>> Criar(ClienteRequest request, CancellationToken ct)
    {
        var criado = await service.CriarAsync(request, ct);
        return CreatedAtAction(nameof(Obter), new { id = criado.Id }, criado);
    }

    /// <summary>Atualização parcial: envie só os campos que deseja alterar.</summary>
    [HttpPatch("{id:int}")]
    public async Task<ActionResult<ClienteDetalheResponse>> Atualizar(int id, ClienteAtualizacaoRequest request, CancellationToken ct) =>
        Ok(await service.AtualizarAsync(id, request, ct));

    /// <summary>Remove o cliente e, em cascata, todos os orçamentos dele.</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Remover(int id, CancellationToken ct)
    {
        await service.RemoverAsync(id, ct);
        return NoContent();
    }
}
