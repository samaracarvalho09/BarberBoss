using BarberBoss.Domain.Enums;
namespace BarberBoss.Domain.Entities;

/// <summary>
/// Faturamento: um serviço prestado na barbearia e o pagamento correspondente.
/// É a entidade gravada na tabela "Billing" do banco.
/// </summary>
public class Billing
{
  public long Id { get; set; }

  // Dia em que o serviço foi realizado (sem horário)
  public DateOnly Date { get; set; }
  public string BarberName { get; set; } = string.Empty;

  // Opcional: o cliente pode não ser identificado
  public string? ClientName { get; set; } = string.Empty;
  public string ServiceName { get; set; } = string.Empty;

  // Valor cobrado; nunca negativo (regra do BillingValidator)
  public decimal Amount { get; set; }
  public PaymentMethod PaymentMethod { get; set; }

  // Faturamentos com status Cancelled não entram no total do período
  public PaymentStatus Status { get; set; }
  public string? Notes { get; set; } = string.Empty;

  // Datas de controle em UTC: criação é preenchida automaticamente,
  // atualização só é preenchida quando o faturamento é alterado (PUT)
  public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
  public DateTime? UpdatedAt { get; set; }
}
