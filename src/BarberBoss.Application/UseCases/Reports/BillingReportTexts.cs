using BarberBoss.Domain.Enums;

namespace BarberBoss.Application.UseCases.Reports;

// Textos em português usados nos relatórios (Excel e PDF)
public static class BillingReportTexts
{
    public const string AUTHOR = "BarberBoss";
    public const string DATE = "Data";
    public const string BARBER = "Barbeiro";
    public const string CLIENT = "Cliente";
    public const string SERVICE = "Serviço";
    public const string PAYMENT_METHOD = "Pagamento";
    public const string STATUS = "Status";
    public const string AMOUNT = "Valor";
    public const string PERIOD_TOTAL = "Total do período (sem cancelados)";

    public static string ToText(this PaymentMethod paymentMethod) => paymentMethod switch
    {
        PaymentMethod.Cash => "Dinheiro",
        PaymentMethod.CreditCard => "Cartão de crédito",
        PaymentMethod.DebitCard => "Cartão de débito",
        PaymentMethod.Pix => "Pix",
        PaymentMethod.EletronicTransfer => "Transferência",
        _ => string.Empty
    };

    public static string ToText(this PaymentStatus status) => status switch
    {
        PaymentStatus.Pending => "Pendente",
        PaymentStatus.Processing => "Processando",
        PaymentStatus.Paid => "Pago",
        PaymentStatus.Declined => "Recusado",
        PaymentStatus.Cancelled => "Cancelado",
        PaymentStatus.Failed => "Falhou",
        PaymentStatus.Refunded => "Reembolsado",
        PaymentStatus.Expired => "Expirado",
        _ => string.Empty
    };
}
