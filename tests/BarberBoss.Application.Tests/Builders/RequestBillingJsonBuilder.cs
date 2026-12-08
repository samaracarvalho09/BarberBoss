using BarberBoss.Communication.Enums;
using BarberBoss.Communication.Requests;

namespace BarberBoss.Application.Tests.Builders;

// Monta pedidos válidos. Cada teste muda só o campo que quer testar.
public static class RequestBillingJsonBuilder
{
    public static RequestBillingJson Valid() => new()
    {
        Date = new DateOnly(2026, 12, 8),
        BarberName = "João",
        ClientName = "Carlos",
        ServiceName = "Corte + Barba",
        Amount = 60m,
        PaymentMethod = PaymentMethod.Pix,
        Status = PaymentStatus.Paid,
        Notes = "Cliente pediu degradê",
    };
}
