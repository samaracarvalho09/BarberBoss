using BarberBoss.Communication.Enums;

namespace BarberBoss.Communication.Responses;

/// <summary>Faturamento completo, devolvido no GET por id e no PUT.</summary>
public class ResponseBillingJson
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

  // Fica null enquanto o faturamento nunca foi alterado
  public DateTime? UpdatedAt { get; set; }
}
