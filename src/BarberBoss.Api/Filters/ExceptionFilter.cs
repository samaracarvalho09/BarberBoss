using System.Data.Common;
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
        switch (context.Exception)
        {
            case BarberBossException barberBossException:
                HandleProjectException(context, barberBossException);
                break;

            // MySqlException herda de DbException: banco fora do ar, conexão recusada...
            case DbException:
                HandleDatabaseError(context);
                break;

            default:
                HandleUnknownError(context);
                break;
        }
    }

    // Erros previstos (404, 400...): cada exceção sabe seu código e suas mensagens
    private static void HandleProjectException(ExceptionContext context, BarberBossException exception)
    {
        SetResult(context, exception.StatusCode, new ResponseErrorJson(exception.GetErrors()));
    }

    // 503 Service Unavailable: o problema é temporário e não é culpa de quem chamou
    private void HandleDatabaseError(ExceptionContext context)
    {
        _logger.LogError(context.Exception, "Erro de banco de dados ao processar {Path}", context.HttpContext.Request.Path);

        SetResult(context, StatusCodes.Status503ServiceUnavailable, new ResponseErrorJson(ResourceErrorMessages.DATABASE_UNAVAILABLE));
    }

    // Erro inesperado: o cliente recebe uma mensagem genérica e o detalhe
    // completo fica no log do terminal, para quem estiver depurando
    private void HandleUnknownError(ExceptionContext context)
    {
        _logger.LogError(context.Exception, "Erro inesperado ao processar {Path}", context.HttpContext.Request.Path);

        SetResult(context, StatusCodes.Status500InternalServerError, new ResponseErrorJson(ResourceErrorMessages.UNKNOWN_ERROR));
    }

    private static void SetResult(ExceptionContext context, int statusCode, ResponseErrorJson response)
    {
        context.Result = new ObjectResult(response) { StatusCode = statusCode };
        context.ExceptionHandled = true;
    }
}
