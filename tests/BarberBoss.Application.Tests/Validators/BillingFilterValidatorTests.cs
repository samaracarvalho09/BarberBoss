using BarberBoss.Application.UseCases.Billings.GetAll;
using BarberBoss.Communication.Requests;
using BarberBoss.Exception;

namespace BarberBoss.Application.Tests.Validators;

// Regras do filtro da listagem: paginação e intervalos coerentes
public class BillingFilterValidatorTests
{
    private static List<string> Errors(RequestBillingFilterJson filter) =>
        new BillingFilterValidator().Validate(filter).Errors.Select(error => error.ErrorMessage).ToList();

    [Fact]
    public void Filtro_padrao_e_valido()
    {
        Assert.Empty(Errors(new RequestBillingFilterJson()));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Pagina_menor_que_1_e_invalida(int page)
    {
        Assert.Equal([ResourceErrorMessages.PAGE_MUST_BE_GREATER_THAN_ZERO], Errors(new RequestBillingFilterJson { Page = page }));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public void Tamanho_da_pagina_fora_de_1_a_100_e_invalido(int pageSize)
    {
        Assert.Equal([ResourceErrorMessages.PAGE_SIZE_OUT_OF_RANGE], Errors(new RequestBillingFilterJson { PageSize = pageSize }));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(100)]
    public void Tamanho_da_pagina_nos_limites_e_valido(int pageSize)
    {
        Assert.Empty(Errors(new RequestBillingFilterJson { PageSize = pageSize }));
    }

    [Fact]
    public void Data_inicial_depois_da_final_e_invalida()
    {
        var filter = new RequestBillingFilterJson
        {
            StartDate = new DateOnly(2026, 12, 10),
            EndDate = new DateOnly(2026, 12, 1),
        };

        Assert.Equal([ResourceErrorMessages.START_DATE_AFTER_END_DATE], Errors(filter));
    }

    [Fact]
    public void Data_inicial_igual_a_final_e_valida()
    {
        var day = new DateOnly(2026, 12, 8);

        Assert.Empty(Errors(new RequestBillingFilterJson { StartDate = day, EndDate = day }));
    }

    [Fact]
    public void Valor_minimo_maior_que_o_maximo_e_invalido()
    {
        var filter = new RequestBillingFilterJson { MinAmount = 100, MaxAmount = 50 };

        Assert.Equal([ResourceErrorMessages.MIN_AMOUNT_GREATER_THAN_MAX_AMOUNT], Errors(filter));
    }

    [Fact]
    public void So_um_lado_do_intervalo_informado_e_valido()
    {
        Assert.Empty(Errors(new RequestBillingFilterJson { StartDate = new DateOnly(2026, 12, 10) }));
        Assert.Empty(Errors(new RequestBillingFilterJson { MaxAmount = 50 }));
    }
}
