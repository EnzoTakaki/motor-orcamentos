using Microsoft.AspNetCore.Mvc;
using MotorOrcamento.Api.Services;

namespace MotorOrcamento.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CatalogoController : ControllerBase
{
    /// <summary>Módulos disponíveis para orçamento (horas e pontos de função).</summary>
    [HttpGet("modulos")]
    public ActionResult<IReadOnlyList<Catalogo.ModuloCatalogo>> Modulos() => Ok(Catalogo.Modulos);
}
