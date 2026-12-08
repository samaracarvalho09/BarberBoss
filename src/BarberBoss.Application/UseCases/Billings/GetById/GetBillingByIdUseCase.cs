using AutoMapper;
using BarberBoss.Communication.Responses;
using BarberBoss.Domain.Repositories.Billings;
using BarberBoss.Exception.ExceptionsBase;
using BarberBoss.Exception;

namespace BarberBoss.Application.UseCases.Billings.GetById;

/// <summary>
/// Busca um faturamento pelo id. Lança NotFoundException (404) quando não existe.
/// </summary>
public class GetBillingByIdUseCase : IGetBillingByIdUseCase
{
    private readonly IBillingReadOnlyRepository _repository;
    private readonly IMapper _mapper;

    public GetBillingByIdUseCase(IBillingReadOnlyRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ResponseBillingJson> Execute(long id)
    {
        var billing = await _repository.GetById(id)
            ?? throw new NotFoundException(ResourceErrorMessages.BILLING_NOT_FOUND);

        return _mapper.Map<ResponseBillingJson>(billing);
    }
}
