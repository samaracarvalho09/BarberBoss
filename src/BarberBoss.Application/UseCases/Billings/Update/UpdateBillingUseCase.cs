using AutoMapper;
using BarberBoss.Communication.Requests;
using BarberBoss.Communication.Responses;
using BarberBoss.Domain.Repositories;
using BarberBoss.Domain.Repositories.Billings;
using BarberBoss.Exception;
using BarberBoss.Exception.ExceptionsBase;

namespace BarberBoss.Application.UseCases.Billings.Update;

/// <summary>
/// Atualiza um faturamento existente: valida o request, confere se o id existe,
/// copia os novos dados, registra a data de alteração e devolve o registro atualizado.
/// </summary>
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

    public async Task<ResponseBillingJson> Execute(long id, RequestBillingJson request)
    {
        // Valida antes de ir ao banco: dado inválido nem precisa de busca
        Validate(request);

        var billing = await _repository.GetById(id)
            ?? throw new NotFoundException(ResourceErrorMessages.BILLING_NOT_FOUND);

        // Copia os dados do request para a entidade existente (Id e CreatedAt são mantidos)
        _mapper.Map(request, billing);
        billing.UpdatedAt = DateTime.UtcNow;

        _repository.Update(billing);
        await _unitOfWork.Commit();

        return _mapper.Map<ResponseBillingJson>(billing);
    }

    // Mesmas regras do cadastro (BillingValidator), com todas as mensagens de erro
    private static void Validate(RequestBillingJson request)
    {
        var result = new BillingValidator().Validate(request);

        if (!result.IsValid)
        {
            var errorMessages = result.Errors.Select(error => error.ErrorMessage).ToList();

            throw new ErrorOnValidationException(errorMessages);
        }
    }
}
