using BarberBoss.Communication.Responses;
using BarberBoss.Exception;
using BarberBoss.Exception.ExceptionsBase;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BarberBoss.Api.Filters;

// Pega qualquer exceção lançada pelos controllers e transforma numa resposta JSON.
public class ExceptionFilter : IExceptionFilter
{
    private readonly ILogger<ExceptionFilter> _logger;

    public ExceptionFilter(ILogger<ExceptionFilter> logger)
    {
        _logger = logger;
    }

    public void OnException(ExceptionContext context)
    {
        if (context.Exception is BarberBossException barberBossException)
        {
            HandleProjectException(context, barberBossException);
        }
        else
        {
            ThrowUnknownError(context);
        }
    }

    // Erros previstos (404, 400...): cada exceção sabe seu código e suas mensagens
    private static void HandleProjectException(ExceptionContext context, BarberBossException exception)
    {
        var errorResponse = new ResponseErrorJson(exception.GetErrors());

        context.HttpContext.Response.StatusCode = exception.StatusCode;
        context.Result = new ObjectResult(errorResponse);
    }

    // Erro inesperado: o cliente recebe uma mensagem genérica e o detalhe
    // completo fica no log do terminal, para quem estiver depurando
    private void ThrowUnknownError(ExceptionContext context)
    {
        _logger.LogError(context.Exception, "Erro inesperado ao processar {Path}", context.HttpContext.Request.Path);

        var errorResponse = new ResponseErrorJson(ResourceErrorMessages.UNKNOWN_ERROR);

        context.HttpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Result = new ObjectResult(errorResponse);
    }
}
