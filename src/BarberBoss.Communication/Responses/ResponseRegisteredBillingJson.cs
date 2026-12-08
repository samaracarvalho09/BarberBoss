using BarberBoss.Communication.Enums;

namespace BarberBoss.Communication.Responses;

/// <summary>Faturamento recém-criado, devolvido no POST (201) junto com o Id gerado.</summary>
public class ResponseRegisteredBillingJson
{
  public long Id { get; set; }
  public DateOnly Date { get; set; }
  public string BarberName { get; set; } = string.Empty;
  public string? ClientName { get; set; } = string.Empty;
  public string ServiceName { get; set; } = string.Empty;
  public decimal Amount { get; set; }
  public PaymentMethod PaymentMethod { get; set; }
  public PaymentStatus Status { get; set; }
  public string? Notes { get; set; } = string.Empty;
  public DateTime CreatedAt { get; set; }
}
