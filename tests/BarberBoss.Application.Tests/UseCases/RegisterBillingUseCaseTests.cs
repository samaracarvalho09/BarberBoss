using BarberBoss.Application.Tests.Builders;
using BarberBoss.Application.Tests.Fakes;
using BarberBoss.Application.UseCases.Billings.Register;
using BarberBoss.Exception;
using BarberBoss.Exception.ExceptionsBase;

namespace BarberBoss.Application.Tests.UseCases;

public class RegisterBillingUseCaseTests
{
    private static (RegisterBillingUseCase useCase, FakeBillingRepository repository) Create()
    {
        var repository = new FakeBillingRepository();
        var useCase = new RegisterBillingUseCase(repository, repository, MapperFactory.Create());

        return (useCase, repository);
    }

    [Fact]
    public async Task Pedido_valido_e_salvo_e_devolve_o_id()
    {
        var (useCase, repository) = Create();
        var request = RequestBillingJsonBuilder.Valid();

        var response = await useCase.Execute(request);

        var saved = Assert.Single(repository.Items);
        Assert.Equal(1, repository.CommitCount);
        Assert.Equal(saved.Id, response.Id);
        Assert.Equal(request.BarberName, saved.BarberName);
        Assert.Equal(request.Amount, saved.Amount);
    }

    [Fact]
    public async Task Pedido_invalido_nao_e_salvo()
    {
        var (useCase, repository) = Create();
        var request = RequestBillingJsonBuilder.Valid();
        request.Amount = -10;
        request.BarberName = "";

        var exception = await Assert.ThrowsAsync<ErrorOnValidationException>(() => useCase.Execute(request));

        Assert.Equal(400, exception.StatusCode);
        Assert.Contains(ResourceErrorMessages.AMOUNT_MUST_BE_ZERO_OR_GREATER, exception.GetErrors());
        Assert.Contains(ResourceErrorMessages.BARBER_NAME_REQUIRED, exception.GetErrors());
        Assert.Empty(repository.Items);
        Assert.Equal(0, repository.CommitCount);
    }
}
