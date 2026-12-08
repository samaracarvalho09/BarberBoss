using BarberBoss.Communication.Responses;

namespace BarberBoss.Application.UseCases.Billings.GetById;

/// <summary>Busca um faturamento pelo id (GET api/Billing/{id}).</summary>
public interface IGetBillingByIdUseCase
{
  Task<ResponseBillingJson> Execute(long id);
}
