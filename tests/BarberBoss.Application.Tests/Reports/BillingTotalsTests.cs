using BarberBoss.Application.Tests.Builders;
using BarberBoss.Application.UseCases.Reports;
using BarberBoss.Domain.Entities;
using BarberBoss.Domain.Enums;

namespace BarberBoss.Application.Tests.Reports;

// Regra: faturamentos cancelados não entram no total do período
public class BillingTotalsTests
{
    [Fact]
    public void Soma_os_valores_dos_faturamentos()
    {
        Billing[] billings =
        [
            BillingBuilder.Create(amount: 35m),
            BillingBuilder.Create(amount: 50m),
            BillingBuilder.Create(amount: 65.50m),
        ];

        Assert.Equal(150.50m, BillingTotals.PeriodTotal(billings));
    }

    [Fact]
    public void Cancelados_nao_entram_no_total()
    {
        Billing[] billings =
        [
            BillingBuilder.Create(amount: 100m, status: PaymentStatus.Paid),
            BillingBuilder.Create(amount: 40m, status: PaymentStatus.Cancelled),
            BillingBuilder.Create(amount: 60m, status: PaymentStatus.Paid),
        ];

        Assert.Equal(160m, BillingTotals.PeriodTotal(billings));
    }

    // Só o "Cancelado" fica de fora: todos os outros status contam
    [Theory]
    [InlineData(PaymentStatus.Pending)]
    [InlineData(PaymentStatus.Processing)]
    [InlineData(PaymentStatus.Paid)]
    [InlineData(PaymentStatus.Declined)]
    [InlineData(PaymentStatus.Failed)]
    [InlineData(PaymentStatus.Refunded)]
    [InlineData(PaymentStatus.Expired)]
    public void Status_diferente_de_cancelado_entra_no_total(PaymentStatus status)
    {
        Billing[] billings = [BillingBuilder.Create(amount: 25m, status: status)];

        Assert.Equal(25m, BillingTotals.PeriodTotal(billings));
    }

    [Fact]
    public void Periodo_so_com_cancelados_tem_total_zero()
    {
        Billing[] billings =
        [
            BillingBuilder.Create(amount: 30m, status: PaymentStatus.Cancelled),
            BillingBuilder.Create(amount: 70m, status: PaymentStatus.Cancelled),
        ];

        Assert.Equal(0m, BillingTotals.PeriodTotal(billings));
    }

    [Fact]
    public void Periodo_vazio_tem_total_zero()
    {
        Assert.Equal(0m, BillingTotals.PeriodTotal([]));
    }

    [Fact]
    public void Faturamento_de_valor_zero_nao_altera_o_total()
    {
        Billing[] billings =
        [
            BillingBuilder.Create(amount: 0m),
            BillingBuilder.Create(amount: 45m),
        ];

        Assert.Equal(45m, BillingTotals.PeriodTotal(billings));
    }

    // decimal não tem o erro de arredondamento do double (0,1 + 0,2 = 0,30000000000000004)
    [Fact]
    public void Centavos_sao_somados_sem_erro_de_arredondamento()
    {
        Billing[] billings =
        [
            BillingBuilder.Create(amount: 0.10m),
            BillingBuilder.Create(amount: 0.20m),
        ];

        Assert.Equal(0.30m, BillingTotals.PeriodTotal(billings));
    }
}
