namespace BarberBoss.Communication.Responses;

/// <summary>Faturamento resumido, usado nos itens da listagem.</summary>
public class ResponseShortBillingJson
{
    public long Id { get; set; }

    public string BarberName { get; set; } = string.Empty;

    public decimal Amount { get; set; }
}
