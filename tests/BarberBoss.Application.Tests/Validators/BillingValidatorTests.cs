using BarberBoss.Application.Tests.Builders;
using BarberBoss.Application.UseCases.Billings;
using BarberBoss.Communication.Enums;
using BarberBoss.Communication.Requests;
using BarberBoss.Exception;

namespace BarberBoss.Application.Tests.Validators;

// Regras: campos obrigatórios não podem ser vazios e o valor deve ser >= 0
public class BillingValidatorTests
{
    private static List<string> Errors(RequestBillingJson request) =>
        new BillingValidator().Validate(request).Errors.Select(error => error.ErrorMessage).ToList();

    [Fact]
    public void Pedido_completo_e_valido()
    {
        Assert.Empty(Errors(RequestBillingJsonBuilder.Valid()));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Nome_do_barbeiro_vazio_e_invalido(string barberName)
    {
        var request = RequestBillingJsonBuilder.Valid();
        request.BarberName = barberName;

        Assert.Equal([ResourceErrorMessages.BARBER_NAME_REQUIRED], Errors(request));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Nome_do_servico_vazio_e_invalido(string serviceName)
    {
        var request = RequestBillingJsonBuilder.Valid();
        request.ServiceName = serviceName;

        Assert.Equal([ResourceErrorMessages.SERVICE_NAME_REQUIRED], Errors(request));
    }

    [Fact]
    public void Data_nao_informada_e_invalida()
    {
        var request = RequestBillingJsonBuilder.Valid();
        request.Date = default;

        Assert.Equal([ResourceErrorMessages.DATE_REQUIRED], Errors(request));
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(-1)]
    [InlineData(-1000)]
    public void Valor_negativo_e_invalido(decimal amount)
    {
        var request = RequestBillingJsonBuilder.Valid();
        request.Amount = amount;

        Assert.Equal([ResourceErrorMessages.AMOUNT_MUST_BE_ZERO_OR_GREATER], Errors(request));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(0.01)]
    [InlineData(150)]
    public void Valor_zero_ou_positivo_e_valido(decimal amount)
    {
        var request = RequestBillingJsonBuilder.Valid();
        request.Amount = amount;

        Assert.Empty(Errors(request));
    }

    [Fact]
    public void Forma_de_pagamento_fora_da_lista_e_invalida()
    {
        var request = RequestBillingJsonBuilder.Valid();
        request.PaymentMethod = (PaymentMethod)99;

        Assert.Equal([ResourceErrorMessages.PAYMENT_METHOD_INVALID], Errors(request));
    }

    [Fact]
    public void Status_fora_da_lista_e_invalido()
    {
        var request = RequestBillingJsonBuilder.Valid();
        request.Status = (PaymentStatus)99;

        Assert.Equal([ResourceErrorMessages.STATUS_INVALID], Errors(request));
    }

    [Fact]
    public void Cliente_e_observacoes_sao_opcionais()
    {
        var request = RequestBillingJsonBuilder.Valid();
        request.ClientName = null;
        request.Notes = null;

        Assert.Empty(Errors(request));
    }

    [Fact]
    public void Pedido_vazio_lista_todos_os_campos_obrigatorios_de_uma_vez()
    {
        var errors = Errors(new RequestBillingJson());

        Assert.Equal(
            [
                ResourceErrorMessages.DATE_REQUIRED,
                ResourceErrorMessages.BARBER_NAME_REQUIRED,
                ResourceErrorMessages.SERVICE_NAME_REQUIRED,
            ],
            errors);
    }
}
