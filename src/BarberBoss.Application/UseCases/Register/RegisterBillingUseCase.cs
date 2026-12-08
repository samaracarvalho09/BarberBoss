using AutoMapper;
using BarberBoss.Communication.Requests;
using BarberBoss.Communication.Responses;
using BarberBoss.Domain.Entities;
using BarberBoss.Domain.Repositories;
using BarberBoss.Domain.Repositories.Billings;
using BarberBoss.Exception.ExceptionsBase;

namespace BarberBoss.Application.UseCases.Billings.Register;

/// <summary>
/// Cadastra um faturamento: valida o request, grava no banco
/// e devolve o registro criado, já com o Id gerado.
/// </summary>
public class RegisterBillingUseCase : IRegisterBillingUseCase
{
    private readonly IBillingWriteOnlyRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public RegisterBillingUseCase(
        IBillingWriteOnlyRepository repository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ResponseRegisteredBillingJson> Execute(RequestBillingJson request)
    {
        // Dados inválidos interrompem aqui com 400, antes de tocar no banco
        Validate(request);

        var entity = _mapper.Map<Billing>(request);

        await _repository.Add(entity);

        // O Commit grava no banco e preenche o Id da entidade
        await _unitOfWork.Commit();

        return _mapper.Map<ResponseRegisteredBillingJson>(entity);
    }

    // Aplica as regras do BillingValidator e reúne todas as mensagens de erro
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
