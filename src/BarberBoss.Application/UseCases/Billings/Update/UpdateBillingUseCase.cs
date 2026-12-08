using AutoMapper;
using BarberBoss.Communication.Requests;
using BarberBoss.Domain.Repositories;
using BarberBoss.Domain.Repositories.Billings;
using BarberBoss.Exception;
using BarberBoss.Exception.ExceptionsBase;

namespace BarberBoss.Application.UseCases.Billings.Update;

public class UpdateBillingUseCase : IUpdateBillingUseCase
{
    private readonly IBillingUpdateOnlyRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateBillingUseCase(
        IBillingUpdateOnlyRepository repository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task Execute(long id, RequestBillingJson request)
    {
        var billing = await _repository.GetById(id)
            ?? throw new NotFoundException(ResourceErrorMessages.BILLING_NOT_FOUND);

        // Copia os dados do request para a entidade existente (Id e CreatedAt são mantidos)
        _mapper.Map(request, billing);
        billing.UpdatedAt = DateTime.UtcNow;

        _repository.Update(billing);
        await _unitOfWork.Commit();
    }
}
