using BarberBoss.Application.Tests.Builders;
using BarberBoss.Application.Tests.Fakes;
using BarberBoss.Application.UseCases.Billings.Delete;
using BarberBoss.Application.UseCases.Billings.GetById;
using BarberBoss.Exception.ExceptionsBase;

namespace BarberBoss.Application.Tests.UseCases;

public class DeleteBillingUseCaseTests
{
    [Fact]
    public async Task Exclui_o_faturamento_e_confirma()
    {
        var repository = new FakeBillingRepository(BillingBuilder.Create(id: 1), BillingBuilder.Create(id: 2));

        await new DeleteBillingUseCase(repository, repository).Execute(1);

        Assert.Equal(2, Assert.Single(repository.Items).Id);
        Assert.Equal(1, repository.CommitCount);
    }

    [Fact]
    public async Task Id_inexistente_gera_404_e_nao_confirma()
    {
        var repository = new FakeBillingRepository(BillingBuilder.Create(id: 1));

        var exception = await Assert.ThrowsAsync<NotFoundException>(
            () => new DeleteBillingUseCase(repository, repository).Execute(999));

        Assert.Equal(404, exception.StatusCode);
        Assert.Single(repository.Items);
        Assert.Equal(0, repository.CommitCount);
    }
}

public class GetBillingByIdUseCaseTests
{
    [Fact]
    public async Task Devolve_o_faturamento_com_o_id()
    {
        var repository = new FakeBillingRepository(BillingBuilder.Create(id: 3, amount: 45m));

        var response = await new GetBillingByIdUseCase(repository, MapperFactory.Create()).Execute(3);

        Assert.Equal(3, response.Id);
        Assert.Equal(45m, response.Amount);
    }

    [Fact]
    public async Task Id_inexistente_gera_404()
    {
        var repository = new FakeBillingRepository();

        var exception = await Assert.ThrowsAsync<NotFoundException>(
            () => new GetBillingByIdUseCase(repository, MapperFactory.Create()).Execute(1));

        Assert.Equal(404, exception.StatusCode);
    }
}
