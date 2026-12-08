using BarberBoss.Api.Filters;
using BarberBoss.Communication.Responses;
using BarberBoss.Exception;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace BarberBoss.Api.Errors;

// Junta num lugar só o tratamento de erros da API inteira. Cada camada pega um tipo de erro:
//
//   1. InvalidModelStateResponse: dado que nem chegou ao controller (tipo errado, JSON quebrado) -> 400
//   2. ExceptionFilter: exceções lançadas pelos casos de uso (validação, não encontrado, banco) -> 400/404/503/500
//   3. UseExceptionHandler: qualquer erro que escape do filtro -> 500
//   4. UseStatusCodePages: respostas de erro sem corpo (rota inexistente, método errado) -> 404/405/415
//
// Em todos os casos o cliente recebe o mesmo formato: { "errorMessages": [ ... ] }
public static class ErrorHandlingExtensions
{
    public static IMvcBuilder AddErrorHandling(this IMvcBuilder mvc)
    {
        return mvc
            .AddMvcOptions(options => options.Filters.Add<ExceptionFilter>())
            .ConfigureApiBehaviorOptions(options =>
            {
                options.InvalidModelStateResponseFactory = InvalidModelStateResponse.Create;

                // Sem isso, o [ApiController] preenche respostas como o 415 com um
                // corpo próprio em inglês, e o UseStatusCodePages não age
                options.SuppressMapClientErrors = true;
            });
    }

    // Chamar logo depois do builder.Build(), antes dos outros middlewares
    public static IApplicationBuilder UseErrorHandling(this IApplicationBuilder app)
    {
        // O próprio middleware registra o erro completo no log
        app.UseExceptionHandler(handler => handler.Run(async context =>
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(new ResponseErrorJson(ResourceErrorMessages.UNKNOWN_ERROR));
        }));

        // Só age quando a resposta de erro ainda não tem corpo
        app.UseStatusCodePages(async statusCodeContext =>
        {
            var response = statusCodeContext.HttpContext.Response;

            var message = response.StatusCode switch
            {
                StatusCodes.Status404NotFound => ResourceErrorMessages.ROUTE_NOT_FOUND,
                StatusCodes.Status405MethodNotAllowed => ResourceErrorMessages.METHOD_NOT_ALLOWED,
                StatusCodes.Status415UnsupportedMediaType => ResourceErrorMessages.UNSUPPORTED_MEDIA_TYPE,
                _ => null
            };

            if (message is not null)
            {
                await response.WriteAsJsonAsync(new ResponseErrorJson(message));
            }
        });

        return app;
    }
}
