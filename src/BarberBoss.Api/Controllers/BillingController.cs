using BarberBoss.Application.UseCases.Billings.Delete;
using BarberBoss.Application.UseCases.Billings.GetAll;
using BarberBoss.Application.UseCases.Billings.GetById;
using BarberBoss.Application.UseCases.Billings.Register;
using BarberBoss.Application.UseCases.Billings.Update;
using BarberBoss.Communication.Requests;
using BarberBoss.Communication.Responses;
using Microsoft.AspNetCore.Mvc;

namespace BarberBoss.Api.Controllers;

/// <summary>
/// Endpoints de faturamento (CRUD). O controller só recebe a requisição,
/// chama o use case e escolhe o status HTTP; regras e validações ficam
/// na Application, e os erros viram resposta no ExceptionFilter.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class BillingController : ControllerBase
{
    // Cadastra um faturamento: 201 com o registro criado, ou 400 se os dados forem inválidos
    [HttpPost]
    [ProducesResponseType(typeof(ResponseRegisteredBillingJson), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register(
        [FromServices] IRegisterBillingUseCase useCase,
        [FromBody] RequestBillingJson request)
    {
        var response = await useCase.Execute(request);

        // 201 Created + cabeçalho Location apontando para GET api/Billing/{id}
        return CreatedAtAction(nameof(GetBillingById), new { id = response.Id }, response);
    }

    // Lista com filtros e paginação: 200 com a página, 204 se nada for encontrado,
    // 400 se os filtros forem inválidos
    [HttpGet]
    [ProducesResponseType(typeof(ResponseBillingsJson), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAllBilling(
        [FromServices] IGetAllBillingUseCase useCase,
        [FromQuery] RequestBillingFilterJson filter)
    {
        var response = await useCase.Execute(filter);

        if (response.TotalItems == 0)
        {
            return NoContent();
        }

        return Ok(response);
    }

    // Busca por id: 200 com o faturamento ou 404 se não existir
    [HttpGet]
    [Route("{id}")]
    [ProducesResponseType(typeof(ResponseBillingJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBillingById(
        [FromServices] IGetBillingByIdUseCase useCase,
        [FromRoute] long id
    )
    {
        var response = await useCase.Execute(id);

        return Ok(response);
    }

    // Atualiza por id: 200 com o registro atualizado, 400 (dados inválidos) ou 404
    [HttpPut]
    [Route("{id}")]
    [ProducesResponseType(typeof(ResponseBillingJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        [FromServices] IUpdateBillingUseCase useCase,
        [FromRoute] long id,
        [FromBody] RequestBillingJson request)
    {
        var response = await useCase.Execute(id, request);

        return Ok(response);
    }

    // Exclui por id: 204 sem corpo ou 404 se não existir
    [HttpDelete]
    [Route("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        [FromServices] IDeleteBillingUseCase useCase,
        [FromRoute] long id)
    {
        await useCase.Execute(id);

        return NoContent();
    }
}
