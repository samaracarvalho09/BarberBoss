using BarberBoss.Communication.Requests;
using BarberBoss.Communication.Responses;

namespace BarberBoss.Application.UseCases.Billings.GetAll;

/// <summary>Lista faturamentos com filtros e paginação (GET api/Billing).</summary>
public interface IGetAllBillingUseCase
{
  Task<ResponseBillingsJson> Execute(RequestBillingFilterJson request);
}
