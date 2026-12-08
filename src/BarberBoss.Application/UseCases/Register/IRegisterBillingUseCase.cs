using BarberBoss.Communication.Requests;
using BarberBoss.Communication.Responses;

namespace BarberBoss.Application.UseCases.Billings.Register;

/// <summary>Cadastra um novo faturamento (POST api/Billing).</summary>
public interface IRegisterBillingUseCase
{
  Task<ResponseRegisteredBillingJson> Execute(RequestBillingJson request);
}
