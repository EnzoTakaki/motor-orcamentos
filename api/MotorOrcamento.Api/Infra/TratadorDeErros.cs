using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MotorOrcamento.Api.Services;

namespace MotorOrcamento.Api.Infra;

// Converte exceções em respostas ProblemDetails (RFC 7807), sem try/catch nos controllers.
public class TratadorDeErros(ILogger<TratadorDeErros> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext http, Exception exception, CancellationToken ct)
    {
        var (status, titulo) = exception switch
        {
            RegraDeNegocioException => (StatusCodes.Status400BadRequest, "Regra de negócio violada"),
            NaoEncontradoException => (StatusCodes.Status404NotFound, "Não encontrado"),
            OperationCanceledException => (499, "Requisição cancelada"),
            _ => (StatusCodes.Status500InternalServerError, "Erro interno"),
        };

        if (status == 500) logger.LogError(exception, "Erro não tratado");

        http.Response.StatusCode = status;
        await http.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = status,
            Title = titulo,
            Detail = status == 500 ? "Ocorreu um erro inesperado. Tente novamente." : exception.Message,
        }, ct);
        return true;
    }
}
