using BarberBoss.Domain.Repositories;
using BarberBoss.Domain.Repositories.Billings;
using BarberBoss.Exception;
using BarberBoss.Exception.ExceptionsBase;

namespace BarberBoss.Application.UseCases.Billings.Delete;

/// <summary>
/// Exclui um faturamento pelo id. Lança NotFoundException (404) quando não existe;
/// em caso de sucesso, o controller responde 204 sem corpo.
/// </summary>
public class DeleteBillingUseCase : IDeleteBillingUseCase
{
    private readonly IBillingWriteOnlyRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteBillingUseCase(IBillingWriteOnlyRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task Execute(long id)
    {
        // Delete devolve false quando não existe faturamento com esse id
        var deleted = await _repository.Delete(id);

        if (!deleted)
        {
            throw new NotFoundException(ResourceErrorMessages.BILLING_NOT_FOUND);
        }

        // Só aqui a exclusão é gravada no banco
        await _unitOfWork.Commit();
    }
}
