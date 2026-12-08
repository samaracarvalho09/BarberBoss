using AutoMapper;
using BarberBoss.Communication.Requests;
using BarberBoss.Communication.Responses;
using BarberBoss.Domain.Repositories.Billings;
using BarberBoss.Exception.ExceptionsBase;

namespace BarberBoss.Application.UseCases.Billings.GetAll;
/// <summary>
/// Lista faturamentos: valida os filtros, consulta o repositório
/// e monta a resposta com os dados de paginação.
/// </summary>
public class GetAllBillingUseCase : IGetAllBillingUseCase
{
    private readonly IBillingReadOnlyRepository _repository;
    private readonly IMapper _mapper;

    public GetAllBillingUseCase(IBillingReadOnlyRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ResponseBillingsJson> Execute(RequestBillingFilterJson request)
    {
        // Filtros inválidos (página, período, faixa de valor) geram 400
        Validate(request);

        var filter = _mapper.Map<BillingFilter>(request);

        var result = await _repository.Filter(filter);

        return new ResponseBillingsJson
        {
            Billings = _mapper.Map<List<ResponseShortBillingJson>>(result.Items),
            Page = filter.Page,
            PageSize = filter.PageSize,
            TotalItems = result.TotalItems,
            // Arredonda para cima: 21 itens com 10 por página = 3 páginas
            TotalPages = (int)Math.Ceiling(result.TotalItems / (double)filter.PageSize)
        };
    }

    // Aplica as regras do BillingFilterValidator e reúne todas as mensagens de erro
    private static void Validate(RequestBillingFilterJson request)
    {
        var result = new BillingFilterValidator().Validate(request);

        if (!result.IsValid)
        {
            var errorMessages = result.Errors.Select(error => error.ErrorMessage).ToList();

            throw new ErrorOnValidationException(errorMessages);
        }
    }
}
