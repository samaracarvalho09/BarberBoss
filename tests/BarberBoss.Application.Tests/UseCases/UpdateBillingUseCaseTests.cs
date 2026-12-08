using BarberBoss.Application.Tests.Builders;
using BarberBoss.Application.Tests.Fakes;
using BarberBoss.Application.UseCases.Billings.Update;
using BarberBoss.Exception;
using BarberBoss.Exception.ExceptionsBase;

namespace BarberBoss.Application.Tests.UseCases;

public class UpdateBillingUseCaseTests
{
    private static UpdateBillingUseCase Create(FakeBillingRepository repository) =>
        new(repository, repository, MapperFactory.Create());

    [Fact]
    public async Task Atualiza_os_dados_e_mantem_id_e_data_de_criacao()
    {
        var existing = BillingBuilder.Create(id: 7, amount: 50m);
        var createdAt = existing.CreatedAt;
        var repository = new FakeBillingRepository(existing);
        var request = RequestBillingJsonBuilder.Valid();
        request.Amount = 80m;

        var response = await Create(repository).Execute(7, request);

        Assert.Equal(7, response.Id);
        Assert.Equal(80m, response.Amount);
        Assert.Equal(80m, existing.Amount);
        Assert.Equal(createdAt, existing.CreatedAt);
        Assert.NotNull(existing.UpdatedAt);
        Assert.Equal(1, repository.CommitCount);
    }

    [Fact]
    public async Task Id_inexistente_gera_404_e_nao_salva()
    {
        var repository = new FakeBillingRepository(BillingBuilder.Create(id: 1));

        var exception = await Assert.ThrowsAsync<NotFoundException>(
            () => Create(repository).Execute(999, RequestBillingJsonBuilder.Valid()));

        Assert.Equal(404, exception.StatusCode);
        Assert.Equal([ResourceErrorMessages.BILLING_NOT_FOUND], exception.GetErrors());
        Assert.Equal(0, repository.CommitCount);
    }

    [Fact]
    public async Task Pedido_invalido_gera_400_sem_ir_ao_banco()
    {
        var existing = BillingBuilder.Create(id: 1, amount: 50m);
        var repository = new FakeBillingRepository(existing);
        var request = RequestBillingJsonBuilder.Valid();
        request.Amount = -1;

        await Assert.ThrowsAsync<ErrorOnValidationException>(() => Create(repository).Execute(1, request));

        Assert.Equal(0, repository.GetByIdCount);
        Assert.Equal(0, repository.CommitCount);
        Assert.Equal(50m, existing.Amount);
    }
}
