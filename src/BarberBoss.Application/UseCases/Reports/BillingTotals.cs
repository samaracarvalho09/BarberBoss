using BarberBoss.Domain.Entities;
using BarberBoss.Domain.Enums;

namespace BarberBoss.Application.UseCases.Reports;

// Regras de cálculo dos relatórios, num lugar só para poderem ser testadas.
public static class BillingTotals
{
    // Regra: faturamentos cancelados não entram no total do período.
    // Todos os outros status (pago, pendente, reembolsado...) entram.
    public static decimal PeriodTotal(IEnumerable<Billing> billings) =>
        billings
            .Where(billing => billing.Status != PaymentStatus.Cancelled)
            .Sum(billing => billing.Amount);
}
