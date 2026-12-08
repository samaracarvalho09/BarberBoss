using BarberBoss.Communication.Requests;
using BarberBoss.Communication.Responses;

namespace BarberBoss.Application.UseCases.Billings.Update;

/// <summary>Atualiza um faturamento existente (PUT api/Billing/{id}).</summary>
public interface IUpdateBillingUseCase
{
    Task<ResponseBillingJson> Execute(long id, RequestBillingJson request);
}
