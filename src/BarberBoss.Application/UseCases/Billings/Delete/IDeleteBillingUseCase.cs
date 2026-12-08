namespace BarberBoss.Application.UseCases.Billings.Delete;

/// <summary>Exclui um faturamento pelo id (DELETE api/Billing/{id}).</summary>
public interface IDeleteBillingUseCase
{
    Task Execute(long id);
}
