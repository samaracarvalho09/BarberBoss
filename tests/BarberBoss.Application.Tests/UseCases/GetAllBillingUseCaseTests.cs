using BarberBoss.Application.Tests.Builders;
using BarberBoss.Application.Tests.Fakes;
using BarberBoss.Application.UseCases.Billings.GetAll;
using BarberBoss.Communication.Requests;
using BarberBoss.Exception.ExceptionsBase;

namespace BarberBoss.Application.Tests.UseCases;

public class GetAllBillingUseCaseTests
{
    private static FakeBillingRepository RepositoryWith(int count) =>
        new(Enumerable.Range(1, count).Select(id => BillingBuilder.Create(id: id)).ToArray());

    [Theory]
    [InlineData(25, 10, 3)]
    [InlineData(20, 10, 2)]
    [InlineData(1, 10, 1)]
    [InlineData(0, 10, 0)]
    public async Task Calcula_o_total_de_paginas(int totalItems, int pageSize, int expectedPages)
    {
        var repository = RepositoryWith(totalItems);
        var useCase = new GetAllBillingUseCase(repository, MapperFactory.Create());

        var response = await useCase.Execute(new RequestBillingFilterJson { PageSize = pageSize });

        Assert.Equal(totalItems, response.TotalItems);
        Assert.Equal(expectedPages, response.TotalPages);
    }

    [Fact]
    public async Task Devolve_so_os_itens_da_pagina_pedida()
    {
        var repository = RepositoryWith(25);
        var useCase = new GetAllBillingUseCase(repository, MapperFactory.Create());

        var response = await useCase.Execute(new RequestBillingFilterJson { Page = 3, PageSize = 10 });

        Assert.Equal([21, 22, 23, 24, 25], response.Billings.Select(billing => billing.Id));
        Assert.Equal(3, response.Page);
    }

    [Fact]
    public async Task Filtro_invalido_gera_400_sem_ir_ao_banco()
    {
        var repository = RepositoryWith(5);
        var useCase = new GetAllBillingUseCase(repository, MapperFactory.Create());

        await Assert.ThrowsAsync<ErrorOnValidationException>(
            () => useCase.Execute(new RequestBillingFilterJson { Page = 0 }));

        Assert.Null(repository.LastFilter);
    }
}
