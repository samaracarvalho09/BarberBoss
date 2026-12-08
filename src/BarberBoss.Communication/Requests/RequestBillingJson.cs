using BarberBoss.Communication.Enums;

namespace BarberBoss.Communication.Requests;

/// <summary>
/// Corpo enviado para cadastrar (POST) ou atualizar (PUT) um faturamento.
/// Regras validadas no BillingValidator: data, barbeiro e serviço obrigatórios,
/// valor maior ou igual a zero e enums com valores válidos.
/// Id, CreatedAt e UpdatedAt não vêm do cliente: são controlados pela API.
/// </summary>
public class RequestBillingJson
{
  public DateOnly Date { get; set; }
  public string BarberName { get; set; } = string.Empty;
  public string? ClientName { get; set; } = string.Empty;
  public string ServiceName { get; set; } = string.Empty;
  public decimal Amount { get; set; }
  public PaymentMethod PaymentMethod { get; set; }
  public PaymentStatus Status { get; set; }
  public string? Notes { get; set; } = string.Empty;
}
