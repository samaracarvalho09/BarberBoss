using BarberBoss.Domain.Entities;
using BarberBoss.Domain.Enums;

namespace BarberBoss.Application.Tests.Builders;

// Monta faturamentos já "salvos", como viriam do banco.
public static class BillingBuilder
{
    public static Billing Create(
        long id = 1,
        decimal amount = 50m,
        PaymentStatus status = PaymentStatus.Paid,
        DateOnly? date = null) => new()
    {
        Id = id,
        Date = date ?? new DateOnly(2026, 12, 1),
        BarberName = "Marcos",
        ClientName = "Cliente",
        ServiceName = "Corte",
        Amount = amount,
        PaymentMethod = PaymentMethod.Cash,
        Status = status,
        CreatedAt = new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc),
    };
}
