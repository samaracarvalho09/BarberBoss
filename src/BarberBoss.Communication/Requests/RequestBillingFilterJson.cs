using BarberBoss.Communication.Enums;

namespace BarberBoss.Communication.Requests;

/// <summary>
/// Parâmetros de query da listagem (GET api/Billing).
/// Regras validadas no BillingFilterValidator.
/// </summary>
public class RequestBillingFilterJson
{
  // Filtros (todos opcionais)
  public long Id { get; set; }
  public DateOnly? StartDate { get; set; }
  public DateOnly? EndDate { get; set; }
  public string? BarberName { get; set; }
  public string? ClientName { get; set; }
  public string? ServiceName { get; set; }
  public PaymentMethod? PaymentMethod { get; set; }
  public PaymentStatus? Status { get; set; }
  public decimal? MinAmount { get; set; }
  public decimal? MaxAmount { get; set; }

  // Paginação: Page a partir de 1, PageSize de 1 a 100
  public int Page { get; set; } = 1;
  public int PageSize { get; set; } = 10;

  // Ordenação: por padrão, data decrescente
  public BillingOrderBy OrderBy { get; set; } = BillingOrderBy.Date;
  public SortDirection Direction { get; set; } = SortDirection.Desc;
}
