using AutoMapper;
using BarberBoss.Communication.Responses;
using BarberBoss.Domain.Repositories.Billings;
using BarberBoss.Exception.ExceptionsBase;
using BarberBoss.Exceptions;

namespace BarberBoss.Application.UseCases.Billings.GetById;

public class GetBillingByIdUseCase : IGetBillingByIdUseCase
{
  private readonly IBillingReadOnlyRepository _billingRepository;
  private readonly IMapper _mapper;

  public GetBillingByIdUseCase(IBillingReadOnlyRepository billingRepository, IMapper mapper)
  {
    _billingRepository = billingRepository;
    _mapper = mapper;
  }

    public async Task<ResponseBillingJson> Execute(long id)
    {
      var result = await _billingRepository.GetById(id);

      if (result is null)
      {
          throw new NotFoundException(ResourceErrorMessages.EXPENSE_NOT_FOUND);
      }

      return _mapper.Map<ResponseBillingJson>(result);   
  }
}